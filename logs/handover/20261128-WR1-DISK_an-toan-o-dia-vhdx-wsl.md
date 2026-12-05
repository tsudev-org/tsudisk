# PHIẾU CON WR1-DISK - An toàn ổ đĩa/VHDX/WSL (bài học sự cố 27-28/11/2026)

- **Mã phiếu**: 20261128-WR1-DISK - **Phiếu gốc**: tsumind-standards `logs/handover/20261128-WR1_khac-phuc-hong-vhdx-wsl-va-bai-hoc-cho-san-pham.md`
- **Từ**: phiên điều phối `tsumind-standards` (tsudev-standards-26), 02/12/2026 - **Đến**: phiên repo `tsudisk` - **Trạng thái**: ĐÓNG (05/12/2026, PR #124)
- **Chuẩn**: `.standards/docs/DISK_AND_WSL_SAFETY.md` v1.0.0 (bộ quy ước `v11.5.0` - sync trước khi làm)
- **Mức**: trung bình - áp cho bản phát hành kế tiếp; xếp Phase theo PLAN của repo, không chen ngang Phase đang chạy.

## 1. Bối cảnh

`ext4.vhdx` của WSL hỏng sau một script thu nhỏ VHDX chạy dở (`fstrim → wsl --shutdown → sleep 8 → diskpart compact`) trên ổ `C:` còn 7%
trống; 346 tệp toàn byte 0. Chi tiết + danh mục kỹ thuật: phiếu gốc mục 1 và chuẩn mục 3.

## 2. Việc của repo này

(a) Chặn mở rộng/thu nhỏ phân vùng khi volume chứa `ext4.vhdx` của WSL đang được dùng (liệt kê theo `DISK_AND_WSL_SAFETY.md` D2.5),
   yêu cầu `wsl --shutdown` và xác nhận VM đã tắt theo điều kiện (D2.2), không chờ cố định N giây.
(b) Tiền kiểm D1: dung lượng trống (< 15% ⇒ chặn trừ xác nhận rõ), `fsutil dirty query`, `MSFT_PhysicalDisk.HealthStatus`, gợi ý `chkdsk /scan`.
(c) Nếu có tính năng "thu nhỏ WSL": thay chuỗi `fstrim → shutdown → sleep 8 → diskpart compact` bằng quy trình D2 (chờ có điều kiện,
   kiểm ổ trống >= kích thước VHDX + 10%, `wsl --export` trước, nhật ký TRƯỚC/SAU bắt buộc - D4).
(d) Sao lưu BCD (`bcdedit /export`) trước mọi thao tác boot.

## 3. Tiêu chí hoàn thành

Test tích hợp Windows Sandbox/VM: bị chặn khi WSL chạy hoặc ổ dưới 15%; nhật ký đủ TRƯỚC/SAU; giả lập ngắt giữa chừng thì lần chạy sau phát hiện và hoàn tác.

## 4. Lưu ý

- Nguyên nhân sự cố là suy luận chưa tái hiện: viết test tái hiện trong VM trước khi kết luận cứng (chuẩn D6).
- Agent KHÔNG chạy `wsl --shutdown`/`--terminate` distro của chính mình khi thử (chuẩn mục 2.1) - thử trong Sandbox/VM.
- Mã mới đọc dữ liệu không tin cậy: ngôn ngữ an toàn bộ nhớ (`LANGUAGE_SELECTION.md` 5.2).

## 5. Kết quả (phiên repo điền)

- 02/12/2026 - phiên điều phối: đặt phiếu (chưa commit ở repo này - phiên repo tự commit cùng Phase xử lý).
- 05/12/2026 - phiên repo: ADR-0015. (a) `Preflight` chặn đổi hình học khi ổ chứa VHDX WSL (D2.5) mà WSL đang chạy/không rõ; "đã
  tắt" = `wsl -l --running -q` không tên VÀ không còn `vmmem`/`vmmemWSL`; TsuDisk không tự tắt WSL, CLI chờ theo điều kiện (hạn 60 giây).
  (b) trống < 15% chặn trừ gõ lại chữ cái; dirty bit (`FSCTL_IS_VOLUME_DIRTY`) chặn + gợi ý `chkdsk /scan`; `HealthStatus=Warning` chặn.
  (c) không có tính năng thu nhỏ WSL (`quet-rac` chỉ báo cáo). (d) `bcdedit /export` đã có ở bước `Backup` trước mọi bước ghi.
  D4.2: lần chạy mới chặn khi còn lần chạy bị ngắt đã chạm bước ghi, ghi nhận bằng `nhat-ky <tệp> --da-xu-ly`. Test đơn vị tiêm lỗi
  (`PreflightTests`); E2E ca 17 trên ổ ảo (giả lập WSL bằng cờ ẩn chỉ cùng `--chi-o-ao`, không ghi `Lxss` thật). Nguyên nhân sự cố
  WR1 KHÔNG được kết luận (D6) - TsuDisk không có VM để tái hiện.
- 05/12/2026 - CI Windows run 47481277319: E2E ca 17 đạt 12/12 (chặn khi WSL chạy/không rõ, ổ dưới 15%, lần chạy bị ngắt; gõ lại chữ cái + WSL tắt thì chạy được; ghi nhận `--da-xu-ly` mở khoá). Phiếu ĐÓNG.
