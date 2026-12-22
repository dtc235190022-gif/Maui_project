# Maui_project (.NET MAUI Learning Path)

Dự án thực hành xây dựng ứng dụng đa nền tảng bằng **.NET MAUI** phục vụ bài thi vấn đáp.

## Các chức năng đã hoàn thành

- **Module 1 & 2 – Phoneword Translator (`MainPage`)**:
  - Chuyển đổi số điện thoại dạng chữ sang số (ví dụ: `1-555-NETMAUI` → `1-555-6386284`).
  - Tách riêng logic xử lý vào lớp `PhonewordTranslator.cs` để dễ bảo trì và tái sử dụng.
- **Module 3 – Tip Calculator (`TipCalculatorPage`)**:
  - Bố cục giao diện bằng **`Grid`** cân đối, hỗ trợ nhập hóa đơn và kéo thanh trượt chọn `% Tip`.
- **Module 4 – Styles, Resources & Rounding**:
  - Sử dụng **`ResourceDictionary` / `Style`** đồng bộ định dạng giao diện.
  - Bổ sung 2 nút làm tròn tổng tiền: **`Round Up`** (`Math.Ceiling`) và **`Round Down`** (`Math.Floor`).
- **Module 5 – Multi-page Navigation (`AppShell` & `AboutPage`)**:
  - Điều hướng đa trang với menu **Flyout** trong `AppShell.xaml` (3 trang: `Phoneword`, `Tip Calculator`, `About`).
  - Thiết kế thẻ thông tin bằng **`Border`** (thay cho `Frame`) và mở liên kết tài liệu Microsoft bằng **`Launcher.Default.OpenAsync()`**.
- **Module 6 – Lưu trữ dữ liệu cục bộ (`Preferences`)**:
  - Tự động lưu và khôi phục mức `% Tip` người dùng đã chọn bằng **`Preferences.Default`** (`Get` / `Set`).

## Công nghệ sử dụng
- .NET MAUI (C#, XAML)
- Visual Studio 2022 / Windows Machine
- Git & GitHub