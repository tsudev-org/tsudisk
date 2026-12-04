# Thành phần bên thứ ba

TsuDisk không sao chép mã nguồn của dự án nào khác. Các thành phần dưới đây được dùng nguyên vẹn qua NuGet/npm.

## Đóng gói trong tsudisk.exe

| Thành phần | Giấy phép | Nguồn |
| --- | --- | --- |
| .NET Runtime 10 | MIT | <https://github.com/dotnet/runtime> |
| System.Management | MIT | <https://github.com/dotnet/runtime> |
| BouncyCastle.Cryptography (chỉ dùng hàm kiểm chữ ký Ed25519 của bản kê phiên bản, ADR-0012) | MIT | <https://github.com/bcgit/bc-csharp> |

## Chỉ dùng khi phát triển (không phát hành)

| Thành phần | Giấy phép | Dùng cho |
| --- | --- | --- |
| xUnit.net | Apache-2.0 | Kiểm thử đơn vị |
| Microsoft.NET.Test.Sdk | MIT | Kiểm thử đơn vị |
| coverlet.collector | MIT | Đo độ bao phủ |
| Astro, marked | MIT | Dựng website disk.tsumind.com |
| Playwright, axe-core | Apache-2.0, MPL-2.0 | Kiểm tra khả năng truy cập website |
| Wrangler | MIT OR Apache-2.0 | Triển khai website |

## Phông chữ website

| Thành phần | Giấy phép |
| --- | --- |
| Be Vietnam Pro | SIL Open Font License 1.1 (`website/public/fonts/OFL-BeVietnamPro.txt`) |
| Montserrat | SIL Open Font License 1.1 (`website/public/fonts/OFL-Montserrat.txt`) |
