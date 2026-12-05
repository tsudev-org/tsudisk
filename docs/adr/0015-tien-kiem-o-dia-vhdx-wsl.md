# ADR-0015: Tiền kiểm ổ đĩa, chặn khi VHDX của WSL đang dùng, phát hiện lần chạy dở (WR1-DISK)

- **Trạng thái**: Chấp nhận - 05/12/2026 (chủ dự án ủy quyền tự chọn phương án, ADR-0018 bộ quy ước)
- **Chuẩn**: `.standards/docs/DISK_AND_WSL_SAFETY.md` D1, D2, D4, D6 - phiếu `20261128-WR1-DISK`

## Bối cảnh

Sự cố 27-28/11/2026: `ext4.vhdx` của WSL hỏng sau chuỗi thu nhỏ chạy dở trên ổ `C:` còn 7% trống. TsuDisk đổi kích thước
phân vùng - đúng loại thao tác chuẩn gọi là rủi ro. Đối chiếu mã ngày 05/12/2026:

| Chuẩn | Đã có | Thiếu |
| --- | --- | --- |
| D1.1 trống < 15% | - | toàn bộ |
| D1.2 `HealthStatus` khác 0 | `CheckHealth` chặn `Unhealthy` | `Warning` mới chỉ cảnh báo |
| D1.3 dirty bit | `ScanVolume` (`Repair -Scan` trực tuyến) | đọc dirty bit |
| D1.4 / D2 mục (d) sao lưu BCD | bước `Backup` luôn `bcdedit /export` trước mọi bước ghi; `mbr2gpt` chỉ `/validate` | - |
| D2 VHDX WSL | - | toàn bộ |
| D4.1 TRƯỚC/SAU | nhật ký ghi `Running` trước, `Done`/`Failed` sau mỗi bước (ghi nguyên tử) | - |
| D4.2 lần chạy sau phát hiện bước bị ngắt | `nhat-ky` đọc + `RecoveryAdvisor` khi người dùng tự hỏi | lần chạy mới không tự kiểm |

## Quyết định

1. **Cổng (port)** `IDiskBackend` thêm 4 hàm chỉ đọc: `SystemDriveLetter`, `ReadVolumeSpace`, `IsVolumeDirty`
   (`FSCTL_IS_VOLUME_DIRTY`, không phụ thuộc ngôn ngữ như `fsutil`), `ReadWsl`.
2. **`Preflight.Evaluate(plan, backend)`** (Core, thuần) áp cho kế hoạch đổi hình học (có bước `ChangesDisk` không phải chỉ
   đổi chữ cái/nhãn). Ổ xét = ổ có chữ cái bị kế hoạch đổi hình học mà còn tồn tại sau kế hoạch + ổ hệ thống:
   - trống < 15% ⇒ chặn, **xác nhận được** chỉ bằng gõ lại chữ cái ổ (CLI `--xac-nhan-o-day <chữ cái>` hoặc gõ khi được hỏi);
   - dirty bit bật ⇒ chặn, gợi ý `chkdsk X: /scan`; không đọc được dirty bit ⇒ ghi nhận, không chặn (`ScanVolume` vẫn chạy);
   - một `ext4.vhdx`/VHDX của WSL nằm trên ổ bị đổi hình học (kể cả ổ bị xoá) và WSL **đang chạy hoặc không rõ** ⇒ chặn,
     không xác nhận được; gợi ý tự chạy `wsl --shutdown`.
3. **TsuDisk KHÔNG tự `wsl --shutdown`** (tắt ngang việc của người dùng). Liệt kê VHDX theo D2.5 (`%LOCALAPPDATA%\wsl\*`,
   `%LOCALAPPDATA%\Packages\*\LocalState`, `HKCU\...\Lxss\*\BasePath` + `VhdFileName`). "Đã tắt" chỉ khi `wsl -l --running -q`
   thoát 0 không tên nào VÀ không còn tiến trình `vmmem`/`vmmemWSL` (D2.2); `wsl.exe` treo/lỗi ⇒ "không rõ" ⇒ chặn. CLI tương tác:
   sau khi người dùng chạy `wsl --shutdown` và nhấn Enter, chờ **theo điều kiện** (`WslStopWaiter`, kiểm mỗi giây, hạn 60 giây,
   hết hạn báo lỗi) - không chờ cố định.
4. **Kiểm hai lần**: CLI/GUI đánh giá trước khi hỏi xác nhận (báo sớm); `PlanRunner` đánh giá lại ngay trước bước đầu tiên
   (chống TOCTOU) và ghi mọi số đo vào nhật ký (D1 "ghi kết quả"). Chạy thử (`--chay-thu`) chỉ ghi, không chặn.
5. **D4.2**: `PlanExecution.Run` (đường chung CLI/GUI) đọc mọi `journal.json` trong thư mục nhật ký; lần chạy thật có trạng thái
   `Running` (bị ngắt) hoặc `NeedsAttention` mà đã chạm bước ghi/WinRE và chưa có tệp `da-xu-ly.txt` ⇒ lần chạy mới dừng
   (`Aborted`) kèm hướng dẫn của `RecoveryAdvisor`. Người dùng xử lý xong ghi nhận bằng `tsudisk nhat-ky <tệp> --da-xu-ly`.
   Không tự hoàn tác sau mất điện: bước bù chỉ đúng trong cùng tiến trình (bố cục sau mất điện chưa chắc như lúc ngắt) - chuẩn
   cho "hoàn tác/hoàn thành"; với đĩa, hướng dẫn cụ thể + chặn là cách an toàn.
6. **`HealthStatus = Warning` ⇒ chặn** (D1.2: khác 0). Cảnh báo khác (nhiệt, độ mòn < 90%) giữ mức cảnh báo.
7. GUI (chỉ có `mo-rong`, `tao`, `doi-ten`): chặn hiện trong kết quả lần chạy như mọi lần `Aborted`; ổ trống < 15% trên GUI
   ⇒ chặn kèm lệnh CLI tương ứng (chưa có ô gõ xác nhận - thêm khi chủ dự án duyệt bố cục).
8. E2E: cờ ẩn `--gia-lap-wsl dang-chay|da-tat` + `--gia-lap-vhdx <đường dẫn>` CHỈ nhận khi có `--chi-o-ao` (không ghi registry
   `Lxss` thật của máy - một khoá giả hiện ra trong `wsl -l` của chủ máy).

## Hệ quả

- Mở rộng `C:` đang đầy (ca dùng phổ biến) phải gõ lại chữ cái - chủ ý theo chuẩn.
- Người dùng WSL phải tắt WSL trước khi đổi kích thước ổ chứa VHDX; thông báo nêu đúng tệp VHDX và lệnh.
- Nhật ký cũ trạng thái `Running` từ bản trước sẽ chặn lần chạy mới tới khi được ghi nhận - đúng ý D4.2.
- Nguyên nhân sự cố WR1 vẫn là suy luận (D6): ADR này không kết luận nguyên nhân.
