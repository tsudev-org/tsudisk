#!/usr/bin/env bash
# gh-ra-quet.sh - Kiểm kê CHỈ ĐỌC tình trạng repo GitHub (phiếu GH1 mục 2.1).
# Dùng:  scripts/gh-ra-quet.sh [owner/repo]     (mặc định: repo của thư mục hiện tại)
# Không sửa gì, không in giá trị bí mật. Một bước lỗi KHÔNG làm dừng cả script.
set -u -o pipefail

command -v gh >/dev/null || { echo "Thiếu 'gh' (https://cli.github.com)"; exit 1; }
gh auth status >/dev/null 2>&1 || { echo "Chưa đăng nhập: chạy 'gh auth login'"; exit 1; }

R="${1:-$(gh repo view --json nameWithOwner --jq .nameWithOwner 2>/dev/null)}"
case "$R" in
  */*) ;;
  *) echo "Không xác định được repo. Truyền dạng owner/repo (không để nguyên <owner>/<repo>)."; exit 1 ;;
esac

BR=$(gh api "repos/$R" --jq .default_branch 2>/dev/null) || {
  echo "Không truy cập được $R (sai tên, hoặc tài khoản gh đang dùng không có quyền)."
  echo "Tài khoản đang dùng: $(gh api user --jq .login 2>/dev/null). Đổi bằng: gh auth switch"
  exit 1
}

# Chạy một API; 403/404 = tính năng tắt/không có quyền -> báo gọn thay vì lỗi.
api() { # $1=nhãn  $2=đường dẫn  $3=jq
  local out
  if out=$(gh api "$2" --jq "$3" 2>&1); then
    [ -n "$out" ] && printf '%s\n' "$out" || echo "(không có)"
  else
    case "$out" in
      *"HTTP 403"*|*"HTTP 404"*) echo "(tắt / không có quyền / repo private không GHAS)" ;;
      *) echo "(lỗi: $(printf '%s' "$out" | head -1))" ;;
    esac
  fi
}

echo "== $R  (nhánh mặc định: $BR)"
echo; echo "-- Workflow ở lượt gần nhất trên $BR (failure = ĐỎ)"
gh run list -R "$R" --branch "$BR" --limit 50 --json workflowName,conclusion,databaseId \
  --jq 'group_by(.workflowName)|map(.[0])|.[]|"\(.conclusion)\t\(.workflowName)\t\(.databaseId)"' 2>&1 \
  | sed 's/^$/(không có)/'
echo; echo "-- Code scanning mở"
api cs "repos/$R/code-scanning/alerts?state=open&per_page=100" \
  '.[]|"\(.number) \(.tool.name) \(.rule.id) \(.most_recent_instance.location.path):\(.most_recent_instance.location.start_line)"'
echo; echo "-- Dependabot mở"
api db "repos/$R/dependabot/alerts?state=open&per_page=100" \
  '.[]|"\(.number) \(.security_advisory.severity) \(.dependency.package.name) \(.dependency.manifest_path)"'
echo; echo "-- Secret scanning mở (chỉ đếm, không in giá trị)"
api ss "repos/$R/secret-scanning/alerts?state=open" 'length'
echo; echo "-- PR mở";    gh pr list -R "$R" --state open 2>&1 | sed 's/^$/(không có)/'
echo; echo "-- Issue mở"; gh issue list -R "$R" --state open 2>&1 | sed 's/^$/(không có)/'
echo; echo "-- Cấu hình bảo mật"
api cfg "repos/$R" '.security_and_analysis // "(không có dữ liệu)"'
echo; echo "Xem log workflow đỏ:  gh run view <databaseId> -R $R --log-failed | tail -80"
