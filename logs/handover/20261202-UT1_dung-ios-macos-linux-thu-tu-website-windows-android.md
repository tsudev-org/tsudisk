# PHIẾU - UT1: thứ tự nền tảng TUYỆT ĐỐI Website → Windows → Android; DỪNG ngay iOS/macOS/Linux

- **Mã phiếu**: 20261202-UT1 - **Từ**: phiên điều phối `tsudev-standards` - **Đến**: phiên của repo `tsudisk`
- **Trạng thái**: ĐÓNG (03/12/2026, phiên 22) - **Mức**: CAO (chủ dự án yêu cầu trực tiếp 02/12/2026, áp NGAY) - **Chuẩn**: bộ quy ước `v12.0.0`,
  `docs/adr/0009-thu-tu-nen-tang-website-windows-android.md`, `LANGUAGE_SELECTION.md` v4.0.0 mục 5.3, `PRODUCT_POLICY.md` v5.0.0 mục 2

## 1. Yêu cầu chủ dự án (nguyên ý)

Mọi dự án `MUST` có website giới thiệu riêng (chuyên nghiệp, hiện đại, gọn gàng/tối giản, không trùng giao diện/tính năng với dự án khác).
Chỉ Windows ⇒ website + phần mềm Windows hoàn thiện (tệp cài `.exe` + lệnh cài qua terminal). Windows + Android ⇒ website + Windows TRƯỚC,
rồi Android. Có cả iOS/macOS/Linux ⇒ website + Windows → Android; **iOS/macOS/Linux tạm dừng, hỏi chủ dự án để ấn định thời gian**, rồi
ghi vào kế hoạch để nhắc. **Mọi dự án đang có định hướng/kế hoạch macOS/iOS phải dừng NGAY** (tiết kiệm thời gian, tốc độ build).
Riêng **Lotus Share** làm song song Linux.

## 2. Đo trên máy (02/12/2026, chỉ đọc)

| Mục | Kết quả |
| --- | --- |
| Workflow dựng macOS/iOS | không thấy |
| Workflow đóng gói Linux | không thấy |
| Workflow phát hành | `release.yml` |
| Thư mục nền tảng | không thấy |

## 3. Việc phải làm

- [x] **NGAY** (không có job nào - đo lại 03/12, cổng 5g ĐẠT): gỡ hoặc tắt mọi job macOS/iOS (`runs-on: macos-*`, `xcodebuild`, `flutter build ios|ipa|macos`, notarize).
  Workflow là tệp nhạy cảm ⇒ PR riêng, chủ dự án duyệt. KHÔNG xoá Release/gói đã phát hành.
- [x] Linux: tắt job đóng gói (`.deb`/`.rpm`/AppImage/Flatpak) (đo: không thấy); job test/lint chạy trên runner Linux mặc định GIỮ (không phải nền tảng).
- [x] (không áp dụng - chưa từng phát hành ở nền tảng dừng) Bản kê phiên bản (nếu sản phẩm đã có bản ở nền tảng dừng): đặt `paused: true` cho nền tảng đó (`APP_INTEGRITY.md` 2.1.1) để người
  dùng hiện có không bị khoá. Lỗi bảo mật mức cao ở bản đã phát hành ⇒ báo chủ dự án, không tự dựng lại pipeline.
- [x] Website: khối nền tảng ghi đúng "Có trên Windows" / "Android: sắp có" / "Linux, macOS, iOS: tạm dừng phát triển";
  tệp `.exe` + lệnh `winget install --id <id> -e` / `scoop install tsumind/<app>` có nút sao chép; bố cục tối giản, không trùng sản phẩm khác.
- [x] `docs/ARCHITECTURE.md` mục "Nền tảng": Website → Windows → Android + ngày đạt cổng Windows (ADR-0009 2.3); nền tảng dừng ghi
  "chờ chủ dự án ấn định". `docs/PLAN.md`: Phase Windows trước Android; bỏ/hoãn Phase iOS/macOS/Linux.
- [x] KHÔNG tự chọn ngày cho iOS/macOS/Linux. Khi Windows + Android đạt cổng (hoặc có lý do người dùng thật) ⇒ hỏi chủ dự án
  (`AskUserQuestion`), có ngày ⇒ thêm Phase `⏰ <ngày>` vào PLAN + dòng `Lịch nền tảng (ADR-0009): <nền tảng> từ DD/MM/YYYY` vào
  ARCHITECTURE + nhắn phiên điều phối để ghi ADR-0009 mục 4.
- [x] Đồng bộ bộ quy ước `v12.0.0` (`./scripts/sync-standards.sh --ref v12.0.0`); cổng `check-standards.sh` 5g đạt.
- [x] Điền mục Kết quả, nhắn phiên điều phối (`ListAgents` → `SendMessage`).

## Kết quả (phiên repo điền)

- Đồng bộ `v12.3.0`; cổng 5g ĐẠT (không job macOS/iOS, không đóng gói Linux). Job test lõi trên `ubuntu-latest` giữ (không phải nền tảng).
- Không có bản phát hành ở nền tảng dừng ⇒ không cần `paused: true`.
- Website (trang chủ khối "Nền tảng" + `/tai-ve/`): "Có trên Windows" / "Linux, macOS: Tạm dừng phát triển" / "Android, iOS: Không áp
  dụng" (điện thoại không cho quản lý phân vùng - lệch câu chữ mẫu "Android: sắp có" có chủ ý, ghi ở `ARCHITECTURE.md` mục 8); `.exe` +
  `scoop install tsumind/tsudisk` có nút sao chép; winget ghi "chờ kho duyệt" (winget-pkgs #489979/#490479/#490487 chưa merge).
- `ARCHITECTURE.md` mục 8: thứ tự + checklist cổng Windows (chưa đạt: winget, NB1, bộ cài ký). Lịch Linux/macOS: chưa có, không tự chọn.
- PR: #110 (tự merge theo ADR-0002 khi xanh)
