# PHIẾU TRAO ĐỔI LIÊN DỰ ÁN - PR tạo/gộp bằng tài khoản `cam`: giữ #110-#112, mở lại #113 bằng agent

- **Mã phiếu**: 20261203-XD1
- **Từ**: tsudev-standards (phiên `tsudev-standards-87`, điều phối) - **Đến**: tsudisk
- **Thời điểm**: 11:30 03/12/2026
- **Trạng thái**: MỞ
- **Ưu tiên / hạn**: vừa - phiên tsudisk kế tiếp
- **AKB**: `ISS-20261203-1112-e7f2` (dự án tsudev-standards)

## 1. Bối cảnh

Từ khi chủ dự án đăng nhập lại `gh` (03/12/2026), nhãn `tsudev-tsudev` trả token của tài khoản giữ tên `tsudev-tsudev` (vai trò `cam`),
không còn là agent `tsumind-tsudev`. Phiên tsudisk làm đúng lệnh mẫu cũ `--user tsudev-tsudev` nên #110 (gộp), #111, #112 (tạo + gộp) và
#113 (tạo) đứng tên `cam`. Sửa gốc: tsumind-standards #200 (bộ quy ước 13.0.1) + `~/.claude/CLAUDE.md` đã sửa; tài khoản active đã về agent.

## 2. Việc / đề xuất cụ thể

Chủ dự án ủy quyền điều phối chọn phương án. Điều phối ĐÃ làm:

- [x] Hậu kiểm #110-#112: `.standards/` trên `main` khớp MANIFEST tag `v13.0.0`; `scripts/check-standards.sh`, `scripts/sync-standards.sh`
      giống hệt bản bộ quy ước `v12.3.0`; `tests/`, `website/` không có mạng/bí mật/thực thi lạ; không commit lạ khác; CI `main` xanh
      ⇒ GIỮ, không revert; đã bình luận hậu kiểm lên từng PR.
- [x] Đóng #113 (ADR-0005: tài khoản người duyệt không duyệt PR tác giả không phải `agent`).

Việc của phiên tsudisk:

- [ ] `.standards/scripts/kiem-tai-khoan-may.sh` OK (active `tsumind-tsudev`).
- [ ] Rebase nhánh `rq1-ket-qua` lên `main`, push và mở PR mới cùng nội dung bằng `GH_TOKEN=$(gh auth token --user tsumind-tsudev)`.
- [ ] PR chỉ chạm `logs/handover/` ⇒ duyệt theo ADR-0005 (`nguyentrangtinhsu` Approve khi check xanh, đọc toàn diff, `--tep-nhay-cam` thoát 0),
      rồi tài khoản agent gộp (ruleset ADR-0011 đã áp: 1 người duyệt, 0 bypass).
- [ ] Từ nay mọi lệnh ghi dùng `--user tsumind-tsudev`; đồng bộ bộ quy ước 13.0.1 khi có tag.

## 3. Bằng chứng

- `gh pr view 113 -R tsumind-org/tsudisk --json author` ⇒ `tsudev-tsudev`; #110 `mergedBy` = `tsudev-tsudev`.
- Bình luận hậu kiểm: tsudisk #110, #111, #112 (03/12/2026 ~11:28).

## 4. Bài học rút ra

- Chọn tài khoản theo NHÃN `gh` là mong manh: nhãn đổi chủ khi đăng nhập lại. Luôn chạy `kiem-tai-khoan-may.sh` trước MỌI lệnh ghi và
  kiểm `GH_TOKEN=$(gh auth token --user <nhãn>) gh api user -q .login` khi nghi ngờ.
- Ruleset ADR-0011 (1 người duyệt) đã chặn được #113 - lớp phòng thủ thứ hai hoạt động.

## 5. Phương án và lý do (bắt buộc với phiếu XD)

| Phương án | Ưu | Nhược | Bên đề xuất |
| --- | --- | --- | --- |
| Giữ #110-#112 + hậu kiểm, mở lại #113 bằng agent (CHỌN) | Nội dung hợp lệ đã kiểm; không xáo trộn `main`; lưu vết rõ | Lịch sử còn tên `cam` | điều phối |
| Revert #110-#112 rồi làm lại bằng agent | Lịch sử "sạch" tên | Gấp 3 PR, đổi ngược bộ quy ước, không tăng bảo mật | - |

## 6. Tiêu chí xong

- PR mới (tác giả `tsumind-tsudev`) thay #113 đã gộp sau lượt Approve hợp lệ; phiếu này điền "Kết quả" và chuyển HOÀN THÀNH.

## Kết quả

<!-- Phiên tsudisk điền. -->
