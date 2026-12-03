#!/usr/bin/env bash
# Deploy website disk.tsumind.com (+ disk.tsudev.com song song tới TM11) theo ADR-0003 bộ quy ước (token tầng).
#
#   scripts/deploy.sh --kiem   # chỉ đọc: token hợp lệ, đúng tài khoản ghim, wrangler đọc được cấu hình
#   scripts/deploy.sh          # --kiem rồi: test:worker + build + wrangler deploy + thẻ deploy-YYYY.MM.DD.N
#
# Thứ tự nạp token (KEY=VALUE, quyền 600, KHÔNG in giá trị):
#   tầng 2  ~/.config/tsumind/tsudisk-cloudflare.env       - hiện KHÔNG có lý do tầng 2 (Worker cùng tài khoản TsuMIND)
#   tầng 1  ~/.config/tsumind/cloudflare-tsumind-workers.env - token Account "Workers Scripts/Routes:Edit"
# `wrangler` chỉ được gọi ở đây (knip không đọc bash) ⇒ `knip.json` khai `ignoreDependencies`.
# CẤM dùng ~/.config/tsumind/cloudflare.env (token hạ tầng của tsumind-infra). Không `wrangler login`.
set -euo pipefail

ACCOUNT_ID_GHIM="9541f44e84433a32b013ec31bae14848" # tài khoản Cloudflare TsuMIND (không phải bí mật)
THU_MUC="$(cd "$(dirname "$0")/.." && pwd)"
CAU_HINH="${XDG_CONFIG_HOME:-$HOME/.config}/tsumind"

chi_kiem=0
case "${1:-}" in
  --kiem) chi_kiem=1 ;;
  "") ;;
  *) echo "Dùng: $0 [--kiem]" >&2; exit 2 ;;
esac

nap_token() {
  local tep
  for tep in "$CAU_HINH/tsudisk-cloudflare.env" "$CAU_HINH/cloudflare-tsumind-workers.env"; do
    if [ -f "$tep" ]; then
      if [ "$(stat -c '%a' "$tep")" != "600" ]; then
        echo "LOI: $tep phải có quyền 600." >&2; exit 3
      fi
      set -a; . "$tep"; set +a
      echo "Token: $(basename "$tep")"
      return 0
    fi
  done
  echo "LOI: thiếu token tầng 1 $CAU_HINH/cloudflare-tsumind-workers.env (👤 chủ dự án tạo theo ADR-0003)." >&2
  exit 3
}

kiem() {
  [ -n "${CLOUDFLARE_API_TOKEN:-}" ] || { echo "LOI: tệp token thiếu CLOUDFLARE_API_TOKEN." >&2; exit 3; }
  if [ -n "${CLOUDFLARE_ACCOUNT_ID:-}" ] && [ "$CLOUDFLARE_ACCOUNT_ID" != "$ACCOUNT_ID_GHIM" ]; then
    echo "LOI: token thuộc tài khoản khác tài khoản ghim trong repo - dừng." >&2; exit 4
  fi
  export CLOUDFLARE_ACCOUNT_ID="$ACCOUNT_ID_GHIM"
  # Token Account: kiểm qua /accounts/<id>/tokens/verify (header đọc từ biến, không -v, không in).
  # Phản hồi giữ trong biến rồi mới phân tích (không `curl | trình thông dịch` - Scorecard Pinned-Dependencies).
  local phan_hoi trang_thai
  phan_hoi=$(curl -sS -H "Authorization: Bearer ${CLOUDFLARE_API_TOKEN}" \
    "https://api.cloudflare.com/client/v4/accounts/${ACCOUNT_ID_GHIM}/tokens/verify")
  trang_thai=$(PHAN_HOI="$phan_hoi" node -e 'try{const j=JSON.parse(process.env.PHAN_HOI);console.log(j.success?(j.result&&j.result.status)||"?":"loi")}catch{console.log("loi")}')
  if [ "$trang_thai" != "active" ]; then
    echo "LOI: token không hợp lệ với tài khoản ghim (trạng thái: $trang_thai)." >&2; exit 4
  fi
  echo "Kiểm token: active, tài khoản ghim khớp."
  (cd "$THU_MUC" && npx --no-install wrangler deploy --dry-run --outdir "$(mktemp -d)" >/dev/null)
  echo "Kiểm cấu hình wrangler (dry-run): đạt."
}

nap_token
kiem
[ "$chi_kiem" = 1 ] && exit 0

cd "$THU_MUC"
npm run test:worker
npm run build
npx --no-install wrangler deploy
node scripts/the-deploy.mjs
