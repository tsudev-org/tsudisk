# PHIẾU CON WR1-DISK - An toàn ổ đĩa/VHDX/WSL (bài học sự cố 27-28/11/2026)

- **Mã phiếu**: 20261128-WR1-DISK - **Phiếu gốc**: tsumind-standards `logs/handover/20261128-WR1_khac-phuc-hong-vhdx-wsl-va-bai-hoc-cho-san-pham.md`
- **Từ**: phiên điều phối `tsumind-standards` (tsudev-standards-26), 02/12/2026 - **Đến**: phiên repo `tsudisk` - **Trạng thái**: MỞ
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
