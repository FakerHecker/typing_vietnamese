# Kiến trúc Gõ Việt

- `Tray.cs` giữ một tiến trình cho mỗi phiên Windows bằng mutex, quản lý biểu tượng, kiểu gõ và vòng lặp thông điệp.
- `WindowsInput.cs` cài hook bàn phím và chuột mức thấp. Phím không cần biến đổi đi thẳng tới ứng dụng. Khi có biến đổi, bộ gõ giữ tiền tố chung, gửi Backspace và Unicode cho phần đuôi qua một lần SendInput. Các sự kiện do ứng dụng tạo được đánh dấu để tránh xử lý lặp. Click, điều hướng và đổi focus kết thúc từ. Ô Edit có ES_PASSWORD được bỏ qua.
- `Engine.cs` giữ tối đa 32 ký tự đang ghép, chọn cụm nguyên âm và vị trí thanh, xuất Unicode dựng sẵn. Khi chuỗi đã biến đổi không thể là âm tiết tiếng Việt (vd. `release`, `book`), engine trả lại đúng phím đã gõ và gõ nguyên văn đến hết từ. `Feed` chỉ có khi biên dịch TEST để mô phỏng chuỗi nhiều từ.
- `Tests/Tones.cs`, `Tests/Editing.cs` và `Tests/Clusters.cs` chứa dữ liệu kỳ vọng. `Tests/Runner.cs` đếm đầu vào phân biệt theo kiểu gõ. `Tests/Controls.cs` kiểm tra chuỗi thay thế trên control thật qua thông điệp cục bộ, không kiểm chứng đường truyền SendInput xuyên tiến trình. `Tests/Menu.cs` thử hook và menu.
- `build.cmd` dùng trình biên dịch C# đi kèm .NET Framework, không tải phụ thuộc.
