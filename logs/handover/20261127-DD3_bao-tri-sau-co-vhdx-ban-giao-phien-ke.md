# PHIẾU DD3 - Bàn giao: sau khi chủ dự án chạy `thu-nho-wsl.ps1` (27/11/2026)

- **Từ**: agent-tsudisk (phiên 19) - **Trạng thái**: MỞ - nối tiếp [`DD2`](20261127-DD2_ra-quet-rac-ubuntu-windows-va-quet-rac.md)
  và [`GH1`](20261127-GH1_ra-quet-khac-phuc-moi-van-de-repo-github-toan-he.md). Không ghi bí mật nào vào phiếu.

## 1. Tình trạng khi đóng phiên
- Chủ dự án sẽ đóng phiên rồi chạy trong PowerShell thường (Windows): `powershell -ExecutionPolicy Bypass -File C:\Users\devng\thu-nho-wsl.ps1`
  (tự xin Admin; dọn Ubuntu journal/apt, Windows Update đã tải, %TEMP% > 3 ngày, dữ liệu còn sót của TeamViewer/WPS/Bitdefender
  nếu đã gỡ; `fstrim`; `wsl --shutdown`; `diskpart compact`; in số TRƯỚC/SAU; log `C:\Users\devng\thu-nho-wsl.log`).
- Số đo trước khi chạy (20:45): C còn 25 GB (93%); `ext4.vhdx` 200.022.163.456 byte (~186 GiB); Ubuntu `df /` dùng 142 GB.
- Đã làm trong phiên (chủ dự án ủy quyền): token thô `~/.api-key-noi-bo-khong-commit/20261111-token1.txt` đã đổi sang
  `TOKEN_NOI_BO_20261111=...` (600; không phiên/tệp nào đọc tệp này - chỉ phiếu DD2 và test nhắc tên); `C:\khoa\doc-cccd.jks`
  chuyển sang `~/.config/tsudev/doc-cccd.jks` (600, khớp sha256, đã xóa bản NTFS và thư mục `C:\khoa`). Đường dẫn keystore của
  app đọc CCCD đặt qua biến `CCCD_KEYSTORE` (README `ubnd/tools/cccd-reader`) nên không gãy; mật khẩu keystore chủ dự án giữ.
- KHÔNG đụng: RustDesk, UltraViewer (đang cài), `C:\build\cccd-reader`, `C:\Temp\sumy-pptr`, Infatica/`lrpjava` (chờ pháp y),
  Thùng rác, `node_modules` repo khác, `.nuget`/`.rustup`/`~/tools`/`Android`.
- Tệp phiên này tạo (chưa push): `scripts/gh-ra-quet.sh`, mục 4a trong GH1, phiếu này.

## 2. VIỆC CỦA PHIÊN MỚI (làm theo thứ tự)
1. Đọc `AGENTS.md`, `logs/STATE.md`, phiếu này, DD2 mục 5-6. `akb start "DD3 xac nhan co VHDX"`; `akb search "vhdx"`.
2. Hỏi chủ dự án các số in cuối script (TRƯỚC/SAU: C trống, `ext4.vhdx`, `df -h /`) và dòng `LOI` nếu có (log ở
   `/mnt/c/Users/devng/thu-nho-wsl.log`). Tự đo lại: `df -h /mnt/c /`, `ls -l /mnt/c/Users/devng/AppData/Local/wsl/*/ext4.vhdx`.
   Kỳ vọng: C trống ~65-75 GB, VHDX nhỏ hơn rõ rệt, `~/projects` còn nguyên.
3. Kiểm chứng dữ liệu nguyên vẹn: `git -C ~/projects/tsudisk status`; `dotnet test tests/TsuDisk.Core.Tests` (kỳ vọng 637 đạt);
   `ls ~/agent-kb`, `~/.config/tsudev/doc-cccd.jks` còn (quyền 600).
4. Nếu số không đạt kỳ vọng: đọc log, tìm nguyên nhân (diskpart không báo thành công, fstrim lỗi, WSL chưa tắt hết); KHÔNG ép
   `--set-sparse --allow-unsafe`. `akb new issue` nếu tốn > 10 phút.
5. Điền DD2 mục 6 (số trước/sau), đóng DD2/DD3, cập nhật `logs/STATE.md`, commit (không Co-Authored-By AI).
6. Việc còn mở: (a) GH1 phần tsudisk: 4 cảnh báo Scorecard (Maintained/CodeReview/Fuzzing/BranchProtection - tư thế, không
   dismiss hàng loạt), PR #100, 77 nhánh cũ 👤 duyệt trước khi xóa; điền mục 4 của GH1 dòng tsudisk từ mục 4a;
   (b) RustDesk/UltraViewer: hỏi chủ dự án giữ hay gỡ; (c) `C:\build\cccd-reader`, `C:\Temp\sumy-pptr`: hỏi chủ dự án;
   (d) Infatica: chờ `tsuguard` + pháp y; (e) `doc-cccd.jks` thuộc app cccd-reader của dự án ubnd: báo phiên `ubnd` đường dẫn mới
   (ListAgents -> SendMessage) và cân nhắc phiếu XK ở repo đó vì tệp từng nằm bản rõ trên NTFS.
7. `akb close` + `akb sync --project tsudisk`; cuối: một dòng "Phiên kế: Phase UI2-B (docs/PLAN.md)".

## 3. Cập nhật 27/11 20:51 - `thu-nho-wsl.ps1` LỖI, đổi sang `.cmd`
- Chạy `.ps1` lần 1: cửa sổ Admin đóng ngay, ổ C không đổi. Log `C:\Users\devng\thu-nho-wsl.log`:
  `Import-Module: Could not load file or assembly 'Microsoft.PowerShell.Commands.Utility' ... expected to contain an assembly manifest`
  - Windows PowerShell 5.1 chạy ở chế độ Admin không nạp được module tiện ích (PowerShell thường vẫn chạy). Chưa rõ nguyên nhân
  (nghi tệp hệ thống/GAC hỏng); gợi ý 👤 `sfc /scannow` + `DISM /Online /Cleanup-Image /RestoreHealth` (Admin) - chưa làm.
- Thay bằng `C:\Users\devng\thu-nho-wsl.cmd` (chỉ cmd + diskpart + wsl + reg, không PowerShell): chuột phải -> Run as administrator.
  `.ps1` đổi tên thành `.ps1.loi-admin`. Số TRƯỚC khi chạy lại vẫn là mục 1 (C trống 25 GB).

## 4. Cập nhật 27/11 21:25 - sfc/DISM
- 👤 đã chạy `sfc /scannow` và `DISM /Online /Cleanup-Image /RestoreHealth` (Admin). DISM treo lâu ở 69,3% rồi KẾT THÚC LỖI
  `0x800f0915` ("repair content could not be found", `C:\Windows\Logs\DISM\dism.log` 21:23:38). Tệp hệ thống nạp module
  PowerShell (Admin) vẫn có thể hỏng. Không chặn việc co VHDX (dùng `.cmd`). Việc sau (tùy chọn, 👤 quyết):
  `DISM /Online /Cleanup-Image /RestoreHealth /Source:wim:<ISO>:1 /LimitAccess` với ISO Windows cùng bản; rồi thử lại `.ps1.loi-admin`.

## 5. Cập nhật 27/11 21:45 - `.cmd` lần 1 dừng giữa chừng, đã sửa
- Lần chạy 1 (21:27): ghi TRƯỚC (C trống 24.803.930.112 byte; VHDX 200.022.163.456 byte), dọn journal/Windows Update, xóa
  `C:\Program Files\TeamViewer`, rồi cửa sổ tự đóng. Nguyên nhân: `echo ... %~1` với đường dẫn `...Program Files (x86)...` có
  `)` chưa trích dẫn trong khối `if (...)` -> cmd thoát cả tệp. WSL CHƯA bị tắt; chưa co.
- Sửa: `echo ... "%~1"` (đã thử với đường dẫn có `(x86)`). Việc đã làm lần 1 an toàn chạy lại (idempotent). Chờ 👤 chạy lại `.cmd`.

## 6. Cập nhật 27/11 22:30 - phiên 20: dọn đầu ra build trong Ubuntu (chủ dự án ủy quyền)
- Bố cục đĩa (Lexar SSD 512 GB, chỉ đọc qua WMI): EFI | C 349 GB | Recovery 1,07 GB | G 129 GB (dữ liệu 15,5 GB) | E 32 GB.
  G không thể nhường dung lượng trực tiếp cho C: thu nhỏ G chỉ tạo ra vùng trống ở cuối G. Muốn vậy phải xoá rồi tạo lại G
  và dời Recovery, nên chủ dự án chọn phương án "Dọn Ubuntu + co VHDX". Ổ E còn 6 GB, G còn 112 GB: không chứa nổi distro.
- Đã xoá 67,0 GB đầu ra build tạo lại được (299 thư mục: `node_modules`, `target`, `bin/obj`, Flutter `build`/`.dart_tool`,
  `.next`), chỉ xoá khi có tệp dự án đi kèm và không có tệp đang được git theo dõi; giữ các thư mục có `.apk/.aab`. Không đụng
  bộ đệm dùng chung `.nuget`/`.gradle`/`~/tools`/`.rustup`/Android. Ubuntu `df /`: 142 GB -> **83 GB**.
- Build lại khi cần: `npm ci`, `cargo build`, `dotnet build`, `flutter pub get`.
- 👤 Việc tiếp: đóng phiên này, chạy `C:\Users\devng\thu-nho-wsl.cmd` (chuột phải -> Run as administrator). Kỳ vọng
  `ext4.vhdx` ~85-90 GB, ổ C trống ~120 GB.
