# PHIẾU BÀN GIAO - TK1: chuyển token nền tảng theo ADR-0003 (tài khoản × nhóm quyền) + deploy production qua CI

- **Mã phiếu**: 20261202-TK1-ADR3 (kèm HT1)
- **Từ**: phiên điều phối (theo ADR-0003 tsumind-standards, đã chấp nhận 02/12/2026, bộ quy ước v10.11.0) - **Đến**: phiên repo `tsudisk`
- **Thời điểm**: 02/12/2026
- **Trạng thái**: MỞ
- **Nhánh git**: chưa tạo (gợi ý `chore/tk1-token-tang`)

## 1. Bối cảnh

ADR-0003 (`.standards/docs/adr/0003-pham-vi-token-theo-tai-khoan-nhom-quyen.md`, `SECURITY_BASELINE.md` 12.6) thay quy tắc 30/11/2026
"mỗi dự án một token": Cloudflare Pages/Workers/D1, Vercel, Render chỉ cấp quyền theo cả account ⇒ token riêng dự án không cô lập được
gì mà nhân số token phải xoay. Bốn tầng: 0 CI production; 1 máy agent `~/.config/tsumind/<nen-tang>-<tai-khoan>-<nhom-quyen>.env`;
2 riêng dự án chỉ khi cô lập được thật/khách/dữ liệu cá nhân; 3 chỉ đọc.
Repo này đang dùng: Cloudflare (kiểm kê `tsumind-standards/logs/TK1_TOKEN_INVENTORY.md`).

## 2. Việc cần làm

- [ ] Đồng bộ `.standards/` lên bản có ADR-0003.
- [ ] Liệt kê mọi chỗ đọc token nền tảng (script deploy, `package.json`, workflow, tài liệu) - grep TÊN tệp/biến, không đọc giá trị.
- [ ] Xếp tầng từng token (ghi lý do vào `AGENTS.md` mục B.1 "Token nền tảng"): Tầng 1; đích tầng 0.
      Token chỉ Pages/Workers/D1 ⇒ tầng 1 (`cloudflare-tsumind-pages.env`, hoặc nhóm `workers` khi chủ dự án tạo).
      Giữ tầng 2 chỉ khi: R2 bucket/zone/repo/domain riêng, dự án khách, hoặc dữ liệu cá nhân production chưa lên tầng 0.
- [ ] `MUST NOT` dùng `~/.config/tsumind/cloudflare.env` (token hạ tầng của `tsumind-infra`) để deploy.
- [ ] Script deploy: đọc tầng 2 (nếu có lý do) → tầng 1; ghim `account_id`/`project_ref` trong repo; `--kiem` chỉ đọc trước khi ghi,
      báo lỗi khi tài khoản của token khác giá trị ghim; không `wrangler login` chung; không in giá trị token.
- [ ] Đích tầng 0: workflow deploy production trong GitHub Actions khi merge `main` (`environment: production` chỉ nhánh `main`,
      Environment secret của repo này - không org secret, action ghim SHA, OIDC khi nền tảng hỗ trợ; dữ liệu cá nhân production ⇒
      required reviewer là chủ dự án). Token CI là token KHÁC token máy agent - 👤 chủ dự án tạo và nhập vào Environment secret.
- [ ] **HT1 - sổ hạn** (`SECURITY_BASELINE.md` 12.6 điểm 4): mỗi token repo dùng (sau khi xếp tầng) phải có dòng trong sổ máy
      `~/.local/share/tsumind/so-han.tsv` - kiểm `python3 ~/.claude/hooks/so-han.py kiem --ngay 400`; thiếu thì báo phiên điều phối TÊN
      tệp + biến + hạn + tên hiển thị trên dashboard (không giá trị) để ghi sổ. Token hết hạn chưa thay ⇒ không gia hạn sớm hơn ngày nhắc.
- [ ] Thiếu token tầng cần ⇒ ghi việc 👤 vào `logs/STATE.md` kèm đúng tầng + nhóm quyền + hạn, làm việc khác tiếp. Agent KHÔNG tự
      tạo/xoay token.

## 3. Tiêu chí xong

- Không còn chỗ nào trong repo đọc token ngoài tầng đã xếp; `--kiem` chạy đạt với token mới; một lần deploy thật (hoặc deploy CI)
  thành công và kiểm chứng trang/dịch vụ chạy.
- `AGENTS.md` B.1 ghi tầng token + nơi ghim `account_id`.
- Báo phiên điều phối: token cũ nào đã hết chỗ dùng (tên tệp, không giá trị) để chủ dự án thu hồi.

## 4. Cảnh báo

- **KHÔNG thu hồi token cũ trước khi chuyển xong + kiểm chứng** (không gián đoạn dịch vụ); việc thu hồi do chủ dự án làm.
- Khoá ký phát hành (updater, keystore, code signing, GPG kho gói) ngoài phạm vi: không gộp, không xoay.
- Kiểm token chỉ bằng `python3 ~/.claude/hooks/noleak-inspect.py <tệp>` (Zero Secret Exposure 12.1).

## 5. Kết quả (phiên repo điền)

- 03/12/2026 (phiên 21): chỗ đọc token: chỉ `website/scripts/deploy.sh` (trước đây `wrangler login` OAuth - đã bỏ). Xếp **tầng 1**
  `~/.config/tsumind/cloudflare-tsumind-workers.env` (Worker cùng tài khoản TsuMIND, không lý do tầng 2); `account_id` ghim ở
  `website/wrangler.jsonc` + `deploy.sh` (báo lỗi nếu token khác tài khoản); `--kiem` chỉ đọc (verify token theo tài khoản + dry-run).
  Không dùng `cloudflare.env`. Deploy thật thành công `deploy-2026.12.03.1`, hai host 200. Sổ hạn: token đã có dòng (hạn 01/01/2027).
  Workflow CI không đọc token Cloudflare nào.
- Token cũ hết chỗ dùng: `~/.config/tsudev/cloudflare.env` (đã bị Cloudflare từ chối 9109 từ 26/11) - chủ dự án có thể thu hồi/xoá.
- Còn: tầng 0 (deploy CI khi merge `main`) = Phase TK1-0 trong `docs/PLAN.md`, chờ 👤 token CI riêng vào Environment `production`.

