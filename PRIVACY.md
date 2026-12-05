# Quyền riêng tư

TsuDisk là phần mềm **ngoại tuyến**: chạy trọn vẹn trên máy của bạn, không cần Internet, **không có tài khoản**.
TsuDisk không thu thập, không gửi dữ liệu người dùng; mạng chỉ để kiểm phiên bản và tải cập nhật.

## TsuDisk đọc gì

- Danh sách đĩa, phân vùng và ổ (qua Windows Storage Management API): số đĩa, tên thiết bị, kích thước, kiểu bảng
  phân vùng, vị trí và loại từng phân vùng, chữ cái ổ, hệ thống tệp, nhãn, dung lượng trống.
- Trạng thái Windows Recovery Environment (`reagentc /info`).

TsuDisk **không đọc nội dung tệp** của bạn. Bước quét hệ thống tệp dùng chức năng kiểm tra cấu trúc NTFS của Windows,
không mở tệp nào.

## TsuDisk ghi gì

Chỉ khi bạn chạy `tsudisk mo-rong`, vào thư mục nhật ký của lần chạy (mặc định `%ProgramData%\TsuDisk\nhat-ky`):
kế hoạch, nhật ký từng bước, bố cục phân vùng trước khi đổi, bản sao lưu BCD, và (nếu dời Recovery chứa WinRE) một
bản sao `Winre.wim`. Các tệp này chứa thông tin kỹ thuật của máy (tên thiết bị đĩa, bố cục). Xóa thư mục đó khi không
cần nữa.

## TsuDisk gửi gì đi

**Không gửi dữ liệu nào của bạn.** Không tài khoản, không đo lường, không theo dõi, không báo lỗi qua mạng. Đường mạng
duy nhất là **kiểm phiên bản**: khi máy có Internet, TsuDisk tải bản kê phiên bản đã ký
`tsumind.com/.well-known/tsudev/versions.json` (mỗi lần chạy lệnh; giao diện tải lúc mở, mỗi 6 giờ và khi quay lại sau ít
nhất 30 phút). Yêu cầu chỉ kèm `User-Agent: TsuMIND/tsudisk` và tên sản phẩm, phiên bản, kênh cài đặt (`X-Tsu-App`) - không
mã cài đặt, không cookie, không thông tin máy. Không có mạng thì TsuDisk vẫn chạy bình thường. Có bản mới thì TsuDisk yêu
cầu cập nhật trước khi chạy tiếp (vẫn xuất được dữ liệu bằng `tsudisk xuat-du-lieu` hoặc nút **Xuất dữ liệu** - tệp `.zip`
chỉ lưu trên máy bạn).

Bạn tự kiểm chứng được: mọi lệnh gọi ra ngoài tiến trình nằm trong `src/TsuDisk.Windows/` (Storage API và các công cụ
hệ thống như `reagentc`, `bcdedit`, `diskpart`, `mbr2gpt`); mã mạng duy nhất là `HttpVersionSource` trong
`src/TsuDisk.Core/Integrity/`; đường mạng được khai trong `network-egress.json` và cổng kiểm tự động chạy trong CI.

## TsuMIND Pro - mã kích hoạt ngoại tuyến

Pro là tuỳ chọn để ủng hộ tác giả. Bạn nhập **mã kích hoạt** (tệp `.tsulic`) bằng `tsudisk kich-hoat <tệp>` hoặc nút
**Mã kích hoạt** của giao diện. TsuDisk kiểm chữ ký mã **ngay trên máy**, không kết nối mạng, rồi lưu mã vào
`%LOCALAPPDATA%\tsumind\tsudisk`. Mã không chứa tên, email hay thông tin thiết bị. Gỡ: `tsudisk kich-hoat --go`.

## Bạn từng đăng nhập ở bản cũ

Bản 26.11.2202 - 26.11.2702 có đăng nhập tài khoản TsuMIND tuỳ chọn. Từ bản này TsuDisk bỏ hẳn tài khoản: lần chạy đầu
tiên tự xoá phiên đăng nhập, mã cài đặt và khoá thiết bị cũ trên máy (`%LOCALAPPDATA%\tsudev\tsudisk`) mà không gửi gì
lên mạng. Dữ liệu tài khoản trên máy chủ tsumind.com được thông báo trước rồi xoá theo Luật Bảo vệ dữ liệu cá nhân; xem
<https://tsumind.com/privacy>.

## Website disk.tsumind.com

Trang tĩnh, không cookie, không công cụ phân tích. Lựa chọn giao diện Sáng/Tối được lưu trong trình duyệt của bạn
(`localStorage`, khóa `tsudev-theme`). Máy chủ (Cloudflare) có thể ghi nhật ký truy cập kỹ thuật như mọi trang web.
Chính sách chung của hệ sinh thái: <https://tsumind.com/privacy>.
