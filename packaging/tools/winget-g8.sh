#!/usr/bin/env bash
# winget-g8.sh - CHỦ DỰ ÁN chạy (phiếu DP-0006 G8): nộp MỘT PR winget mã `tsumind.TsuDisk` ở bản phát hành mới nhất, rồi đóng mọi
# PR mã cũ `tsudev.TsuDisk` còn mở của tài khoản đóng gói. Agent không chạy phần ghi: lệnh dùng token người duyệt bị `deny` trên máy.
#
#   bash packaging/tools/winget-g8.sh --xem-truoc    # chỉ đọc: sinh manifest, liệt kê PR sẽ đóng (agent chạy được)
#   bash packaging/tools/winget-g8.sh                # nộp PR mới + đóng PR cũ (tài khoản nguyentrangtinhsu, KHÔNG đổi tài khoản active)
#
# Dừng (không ghi gì) khi: mã cũ đã có trong winget-pkgs (cần cầu nối PACKAGING.md 2.3), không sinh được manifest, hoặc nộp PR mới lỗi.
# Không in token.
set -euo pipefail
cd "$(dirname "$0")/../.."

TAI_KHOAN=nguyentrangtinhsu
UP=microsoft/winget-pkgs
MA_CU=tsudev.TsuDisk
MA_MOI=$(node -p "require('./packaging/package.json').winget")
XEM_TRUOC=0
[[ "${1:-}" == "--xem-truoc" ]] && XEM_TRUOC=1

TAG=$(gh release view -R tsumind-org/tsudisk --json tagName --jq .tagName)
VER=${TAG#v}
NGAY=$(TZ=Asia/Ho_Chi_Minh date -d "$(gh release view "$TAG" -R tsumind-org/tsudisk --json publishedAt --jq .publishedAt)" +%F)
echo "[g8] bản mới nhất: $VER (phát hành $NGAY), mã mới: $MA_MOI"

# Mã cũ đã được duyệt ⇒ không đóng PR, phải làm cầu nối (PACKAGING.md 2.3).
if gh api "repos/$UP/contents/manifests/t/tsudev/TsuDisk" >/dev/null 2>&1; then
  echo "[g8] DỪNG: $MA_CU đã có trong $UP - làm cầu nối theo PACKAGING.md 2.3, không đóng PR." >&2
  exit 2
fi

TAM=$(mktemp -d)
trap 'rm -rf "$TAM"' EXIT
gh release download "$TAG" -R tsumind-org/tsudisk -p SHA256SUMS.txt -D "$TAM" >/dev/null
node packaging/tools/winget-manifest.mjs --version "$VER" --sums "$TAM/SHA256SUMS.txt" --out "$TAM/out" --date "$NGAY"

mapfile -t CU < <(gh pr list -R "$UP" --author "$TAI_KHOAN" --state open --search "$MA_CU in:title" --json number,title \
  --jq ".[] | select(.title | contains(\"$MA_CU\")) | .number")
echo "[g8] PR mã cũ còn mở (${#CU[@]}): ${CU[*]:-không có}"

if (( XEM_TRUOC )); then
  find "$TAM/out" -name '*.yaml' -printf '  %P\n'
  echo "[g8] xem trước xong - chưa ghi gì."
  exit 0
fi

KQ=$(WINGET_TOKEN=$(gh auth token --user "$TAI_KHOAN") node packaging/tools/winget-submit.mjs --root "$TAM/out" --version "$VER")
echo "$KQ"
PR_MOI=$(grep -oE 'https://github.com/microsoft/winget-pkgs/pull/[0-9]+' <<<"$KQ" | head -1)
[[ -n "$PR_MOI" ]] || { echo "[g8] DỪNG: không lấy được PR mới - chưa đóng PR cũ." >&2; exit 1; }

for n in "${CU[@]}"; do
  GH_TOKEN=$(gh auth token --user "$TAI_KHOAN") gh pr close "$n" -R "$UP" \
    --comment "Superseded by $PR_MOI: the package identifier was renamed to $MA_MOI before its first approval (no users installed $MA_CU). Closing to keep a single submission." >/dev/null
  echo "[g8] đã đóng #$n"
done
echo "[g8] xong: PR còn lại $PR_MOI"
