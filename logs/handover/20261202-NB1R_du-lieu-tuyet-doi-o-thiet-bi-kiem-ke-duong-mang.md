# PHIẾU - NB1R: dữ liệu tuyệt đối ở thiết bị - kiểm kê đường mạng, gỡ tài khoản/báo lỗi mạng, khai `network-egress.json`

- **Mã phiếu**: 20261202-NB1R - **Từ**: phiên điều phối `tsudev-standards` - **Đến**: phiên của repo `tsudisk`
- **Trạng thái**: HOÀN THÀNH - 05/12/2026 (PR #121 gộp `9012481`) - **Mức**: CAO - **Chuẩn**: bộ quy ước `v12.0.0`, `docs/adr/0008-du-lieu-tuyet-doi-o-thiet-bi.md`,
  `PRODUCT_POLICY.md` v5.0.0 mục 7, `APP_INTEGRITY.md` v2.0.0, `SECURITY_BASELINE.md` 12.8
- **Hạn**: trước bản phát hành kế tiếp của repo (cổng `check-standards.sh` 5f đang LƯU Ý, sẽ TRƯỢT khi có `network-egress.json`)

## 1. Quyết định chủ dự án (02/12/2026, D-NB1)

"Tuyệt đối - chỉ kiểm phiên bản": KHÔNG có đường đưa dữ liệu/tài nguyên người dùng lên internet. Mạng chỉ dùng: E1 GET bản kê phiên bản
có chữ ký, E2 tải gói đã ký, E3 cơ chế cửa hàng, E4 mạng nội bộ (`LOCAL_SYNC.md`), E5 ngoại lệ chức năng chính có ADR repo + chủ dự án
duyệt. Bỏ tài khoản/đăng nhập, telemetry, báo lỗi qua mạng (thay bằng "Xuất báo lỗi ra tệp"), chứng thực gửi máy chủ, SDK bên thứ ba có
mạng, phông/CDN tải lúc chạy, cấu hình từ xa. Pro: cửa hàng hoặc mã kích hoạt ngoại tuyến `.tsulic`.

## 2. Đo trên máy (02/12/2026, cổng egress với tệp khai tạm chỉ có `tsumind.com`/`github.com`)

36 vị trí - `tsudev.com` ×25, `disk.tsudev.com` ×8, `aka.ms` ×1, `scoop.sh` ×1, `docs.sigstore.dev` ×1

Số đo là điểm khởi đầu: có thể gồm liên kết tài liệu, không gian tên định dạng tệp (khai `neutral_hosts`), công cụ dựng (khai
`scan_exclude` + lý do). Mỗi vị trí còn lại là một đường mạng phải gỡ hoặc khai đúng E1-E5.

## 3. Việc phải làm

- [ ] Kiểm kê (ghi bảng vào mục Kết quả): mọi đường mạng (URL, client HTTP/WebSocket, SDK), tài khoản/đăng nhập, báo lỗi/telemetry,
  chứng thực app, phông/CDN, vị trí dữ liệu, `allowBackup`, quyền mạng Android.
- [ ] Lập Phase gỡ trong `docs/PLAN.md` (bản phát hành kế tiếp); sản phẩm đã có tài khoản trên máy chủ ⇒ thông báo trước + cho xuất + xoá
  theo Luật 91/2025/QH15, ghi nhật ký xoá (ADR-0008 mục 3); người đã mua Pro theo tài khoản ⇒ báo chủ dự án cấp `.tsulic`.
- [ ] Chép `.standards/templates/network-egress.json` ra gốc repo, khai đúng; `.standards/scripts/check-network-egress.sh` đạt.
- [ ] Test chế độ máy bay (đủ tính năng trừ kiểm cập nhật) + đo proxy trước phát hành: 0 yêu cầu ngoài E1-E5.
- [ ] Cần internet cho chức năng chính ⇒ ADR repo theo khuôn E5 (ADR-0008 mục 2.3) + chủ dự án duyệt, khai `exceptions`.
- [ ] `/privacy`: "không thu thập, không gửi dữ liệu người dùng; mạng chỉ để kiểm phiên bản/tải cập nhật".
- [ ] Điền mục Kết quả, nhắn phiên điều phối.

## Kết quả (phiên repo điền)

- 04/12/2026 (phiên 29): **kiểm kê xong** - bảng đầy đủ ở `docs/adr/0014-bo-tai-khoan-du-lieu-o-thiet-bi.md` mục 1.1. Tóm tắt: 7 đường
  (N1-N4 OIDC đăng nhập/làm mới/JWKS/quyền lợi, N7 khoá thiết bị TPM-DPoP ⇒ GỠ; N5 bản kê phiên bản = E1 ⇒ GIỮ, bỏ điều kiện đăng nhập;
  N6 liên kết mở trình duyệt trang tĩnh ⇒ giữ, gỡ `id.tsumind.com`). Không telemetry, báo lỗi mạng, SDK mạng, phông CDN, cấu hình từ xa.
  Cổng tĩnh với tệp khai nháp: 1 vi phạm (`website/src/pages/tai-ve.astro:99` `docs.sigstore.dev` - khai `allow_open_in_browser`).
  Lưu ý cho bộ quy ước: cổng tĩnh không thấy N1-N4 vì cùng máy chủ `tsumind.com` với E1 - repo phải gỡ bằng mã + test kiến trúc.
- Phase gỡ: `docs/PLAN.md` Phase NB1; ADR-0014 **Chấp nhận** 04/12/2026 (chủ dự án ủy quyền).
- 05/12/2026: mã xong trên nhánh `refactor/nb1-bo-tai-khoan` - gỡ N1-N4 + N7, N5 cho mọi bản (chỉ `X-Tsu-App`), Pro `.tsulic`, dọn dấu vết
  bản cũ; `network-egress.json` + cổng 5f ĐẠT; test chế độ máy bay = E2E ca 16; `/privacy` câu chuẩn. Phía máy chủ: phiếu `tsumind` XD-0005.
  E2E Windows XANH (ca 16 máy bay, G12) trên PR #121.
- 05/12/2026 **đo proxy** (bản build nhánh NB1, phiên bản 26.11.2702, máy chủ dự án, proxy CONNECT ghi nhật ký): `danh-sach` ⇒ đúng 1 kết nối
  `CONNECT tsumind.com:443` (2 GET bản kê chung kết nối), không đích nào khác; `phien-ban`, `tai-khoan` (đã gỡ, mã 2) ⇒ 0 kết nối;
  `kich-hoat` ⇒ 1 kết nối `tsumind.com` (cổng phiên bản chạy trước mọi lệnh trừ `phien-ban`/`tro-giup`/`xuat-du-lieu` - đúng thiết kế E1).
  Header kiểm bằng test đơn vị (`Nguon_http_chi_gui_X_Tsu_App_dung_khuon_E1`). ⇒ Tiêu chí "0 yêu cầu ngoài E1-E5" ĐẠT. PR #121 gộp `main`
  `9012481` ⇒ HOÀN THÀNH. Khoá công khai `tsu-lic-2026` ghim 05/12/2026.
