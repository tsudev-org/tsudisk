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
