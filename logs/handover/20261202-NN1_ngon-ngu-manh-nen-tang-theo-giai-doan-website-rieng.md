# PHIẾU - NN1: ngôn ngữ mạnh, nền tảng theo giai đoạn, website sản phẩm riêng (bộ quy ước v11.0.0 + v11.1.0)

- **Mã phiếu**: 20261202-NN1 - **Từ**: phiên điều phối (tsumind-standards) - **Đến**: phiên repo `tsudisk`
- **Trạng thái**: ĐÓNG (03/12/2026, phiên 22) - **Gốc**: chủ dự án yêu cầu 02/12/2026; bộ quy ước phiếu `20261202-NN1`, `20261202-PH1`
- **Ưu tiên**: thường - làm sau việc đang dở; khai báo (mục 2) là PR nhỏ, phần thiếu thành Phase riêng trong `docs/PLAN.md`

## 1. Đồng bộ

`./scripts/sync-standards.sh --ref v11.1.0` (hai lượt), đọc CHANGELOG mục 11.0.0 + 11.1.0 ("Hướng dẫn nâng cấp").
Áp ngay (đã có trong `~/.claude/CLAUDE.md`): `AGENT_PROTOCOL.md` 4.3.1 ngưỡng ngữ cảnh 60/75/85% ⇒ bàn giao rồi dừng; 7.1 phối hợp giữa phiên.

## 2. Việc

### 2.1. Ngôn ngữ mạnh + kiến trúc bảo mật, nền tảng theo giai đoạn (`LANGUAGE_SELECTION.md` v3.0.0 mục 5.2, 5.3)

- `docs/ARCHITECTURE.md` (tạo nếu chưa có) thêm mục **"Nền tảng theo giai đoạn"**: loại sản phẩm, GĐ1/GĐ2/GĐ3 theo bảng 5.3, GĐ hiện tại,
  nền tảng ĐÃ phát hành (giữ nguyên, không gỡ - điểm 4), cổng sang GĐ kế (điểm 2). Đảo thứ tự ⇒ ghi lý do + AKB `decision` (điểm 6).
- `AGENTS.md` mục B.1: 2 dòng mới (theo `templates/AGENTS.downstream.md`): "Nền tảng theo giai đoạn", "Website sản phẩm".
- Đối chiếu 6 quy tắc mục 5.2 (`strict`, mã đọc dữ liệu không tin cậy an toàn bộ nhớ + fuzz, Rust `forbid(unsafe_code)` ở lõi,
  cảnh báo = lỗi trong CI, `docs/THREAT_MODEL.md`, định dạng/giao thức mới mang phiên bản + tên thuật toán). Khoảng trống ⇒ Phase trong
  `docs/PLAN.md`; bật cảnh báo = lỗi ở **PR riêng** sau khi sửa hết cảnh báo. KHÔNG viết lại stack đang chạy (mục 8 điểm 5).
- CI: không gỡ job/`ios/` đã có; không thêm job cho nền tảng chưa tới giai đoạn (điểm 3).

### 2.2. Website sản phẩm (`PRODUCT_POLICY.md` mục 5.1)

- Khai trong `docs/ARCHITECTURE.md` mục **"Website sản phẩm"**: host (`<ten>.tsumind.com`), kiểu hero (ảnh lớn / thiết bị đặt nghiêng /
  bản chạy thử tương tác / video nền...), thứ tự khối, điểm nhấn riêng. Website `MUST` khác sản phẩm khác ít nhất ở kiểu hero **và** bố cục
  khối tính năng - không sao chép trang của sản phẩm khác rồi đổi chữ.
- Đối chiếu khối bắt buộc (mục 5.1 điểm 4: hero có hình, tính năng, nền tảng + tải về ghi rõ giai đoạn, bảo mật và quyền riêng tư, câu hỏi
  thường gặp, nhật ký phiên bản, `/privacy`, `/terms`, khối hệ sinh thái) và kỹ thuật (điểm 5: ngân sách tốc độ, CSP/HSTS, SEO, JSON-LD).
  Thiếu ⇒ ghi thành Phase trong `docs/PLAN.md` (không làm vội trong PR khai báo).
- Chưa có website ⇒ Phase dựng website ở `docs/PLAN.md` (Astro tĩnh trên Cloudflare Pages, token theo ADR-0003).

## 3. Ranh giới

- Chỉ sửa repo này; giữ khoá ký/updater, định danh app (đổi định danh ⇒ bẫy thư mục dữ liệu `TSUMIND_MIGRATION.md` 0.5.1), tên cũ được bảo vệ.
- Việc chạm repo khác ⇒ phiếu ở repo đó + nhắn phiên giữ nó (`AGENT_PROTOCOL.md` 7.1). Cái hay có tác động toàn hệ ⇒ phiếu cho bộ quy ước.

## 7. Kết quả (phiên repo điền)

- Đồng bộ: `v12.3.0` (ba lượt; script sync cũ được thay bằng bản trung tâm); `check-standards.sh` đạt, LƯU Ý 5e/5f để Phase NB1.
- Nền tảng (thay "GĐ" theo v12 / ADR-0009): sản phẩm chỉ Windows - Website ✅ → Windows (đã phát hành 26.11.2702, **chưa đạt cổng
  hoàn thiện**: winget chờ moderator, `app-integrity.json` + `network-egress.json` ở Phase NB1, bộ cài ký ở giai đoạn 3). Android/iOS
  không áp dụng (công cụ phân vùng ổ đĩa máy tính); Linux/macOS tạm dừng, chưa có lịch. `docs/ARCHITECTURE.md` mục 8.
- Website: `disk.tsumind.com`; hero kiểu **bảng thao tác dòng lệnh 3 bước** trên hoạ tiết thanh phân vùng SVG; khối: hero → bản ghi
  terminal thật → lưới tính năng → 4 cam kết an toàn → Nền tảng (+ Scoop có nút sao chép) → chân trang hệ sinh thái. `ARCHITECTURE.md` mục 9.
- Khoảng trống → Phase **WEB1** trong `docs/PLAN.md`: website TypeScript strict + `astro check` (quy tắc 5.2 điểm 1/4), JSON-LD, FAQ,
  hero có ảnh, 301 `/privacy` `/terms`, `hreflang` (hỏi chủ dự án về bản tiếng Anh). C#: nullable + cảnh báo = lỗi, fuzz GPT, THREAT_MODEL,
  định dạng `tsudisk-export/1` đã đạt.
- PR: #110 (tự merge theo ADR-0002 khi xanh)

## Bài học rút ra

- Cổng `check-dist` chỉ cho một `<script src="/theme.js">` ⇒ tương tác nhỏ (nút sao chép) gộp vào `theme.js`, nút ẩn sẵn và chỉ hiện khi có
  Clipboard API (không JS vẫn đọc/chọn được lệnh).
