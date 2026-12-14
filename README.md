# Gõ Việt 1.0.1 cho Windows

## Bắt đầu

1. Chọn bàn phím **English (United States) – US** bằng Windows + Space. Tắt UniKey, OpenKey và các bộ gõ khác để tránh xử lý phím hai lần.
2. Chạy `bin\GoViet.exe` trực tiếp trên Windows có .NET Framework 4.x. Không cần cài đặt hoặc cấp quyền quản trị. Nếu không thấy biểu tượng **V**, mở vùng biểu tượng ẩn cạnh đồng hồ.
3. Gõ `Tooi yeeu tieengs Vieetj!` để nhận **Tôi yêu tiếng Việt!**. Bấm trái biểu tượng hoặc nhấn rồi thả Ctrl + Shift để chuyển giữa **V** (tiếng Việt) và **E** (gõ nguyên phím). Nếu Windows cũng đổi bố trí bàn phím khi dùng tổ hợp này, hãy dùng chuột.
4. Bấm phải biểu tượng để chọn Telex, VNI hoặc Thoát. Mỗi lần khởi động dùng Telex. Ứng dụng không tự chạy cùng Windows.

## Cách gõ

- Telex: `s f r x j` thêm dấu sắc, huyền, hỏi, ngã, nặng. `aa aw ee oo ow uw dd` cho â, ă, ê, ô, ơ, ư, đ. Ví dụ: `dduowngf` cho **đường**.
- VNI: `1 2 3 4 5` thêm năm dấu theo cùng thứ tự. `a6 a8 e6 o6 o7 u7 d9` cho â, ă, ê, ô, ơ, ư, đ. Ví dụ: `d9uo7ng2` cho **đường**.
- Telex dùng `z`, VNI dùng `0` để bỏ dấu và dấu phụ trong từ đang gõ. Bộ gõ đặt dấu kiểu **hòa**, **thúy**. Backspace xóa một chữ hiển thị.
- Khi gõ Telex, thử `Hello world this is a test` hoặc `Tooi love you` → **Tôi love you**. Sau một từ tiếng Anh trong danh sách ngoại tuyến và một dấu cách, bộ gõ giữ nguyên chữ khi chúng còn khớp với từ tiếng Anh tiếp theo. Nếu gõ tiếp thành `tooi`, bộ gõ chuyển lại thành **tôi**.
- Với một số tiền tố mơ hồ, Telex chờ thêm phím chứ không dùng bộ đếm thời gian. Ví dụ, `ex` vẫn hiện **ex**. Gõ tiếp `t` thì `ext` và phần còn lại của `extension` giữ nguyên. Nhấn Space hoặc dấu câu ngay sau `ex` thì nhận **ẽ**. Tương tự, `bes` + Space cho **bé**, còn `best` giữ nguyên. Hãy kết thúc từ trước khi di chuyển con trỏ hoặc đổi cửa sổ.
- Gõ `the moon` để nhận **the moon**, `hocj moon` để nhận **học môn**. Khi từ ngay trước có dấu tiếng Việt, bộ gõ ưu tiên cách ghép tiếng Việt hợp lệ. Khi chưa có ngữ cảnh, các từ như `moon`, `now`, `see` được giữ nguyên. Dấu câu xóa ngữ cảnh.
- Một số tổ hợp như `aa`, `aw`, `ow` và `w` có thể hiện nguyên phím cho tới khi kết thúc từ. Ví dụ, `aa` + Space cho **â**, còn `Aaron` giữ nguyên. Gõ `coffee` không mất chữ **f** thứ hai.
- Các lệnh Telex ngắn như `as` và `six` cho **á** và **sĩ** khi gõ riêng, nhưng `hello as` và `the six` giữ nguyên. Từ đầu câu hoặc từ ngoài danh sách vẫn có thể nhảy dấu. Một số chuỗi như `this` được ưu tiên giữ nguyên ngay cả đầu câu.
- Dùng chế độ E khi gõ mật khẩu, mã nguồn, đường dẫn hoặc đoạn tiếng Anh dài. Không phải ứng dụng nào cũng báo cho Windows biết đâu là ô mật khẩu.

## Giới hạn tương thích

Ứng dụng nhận phím từ bàn phím vật lý theo bố trí US. Phần mềm dùng vùng nhập riêng, gợi ý tự hoàn thành, quyền cao hơn, phiên điều khiển từ xa hoặc chặn phím tổng hợp có thể không nhận đúng chữ. Bộ gõ không đọc lại văn bản đã có trong tài liệu. Sau khi di chuyển con trỏ, hãy gõ lại cả từ nếu cần sửa dấu. Đây chưa phải bộ gõ TSF.

Bộ gõ chỉ giữ tạm từ đang xử lý và trạng thái ngôn ngữ của từ trước trong RAM, không ghi nhật ký phím, không dùng clipboard và không gửi nội dung qua mạng. Không có chữ ký số.

## Kiểm tra

Chạy `build.cmd` từ thư mục dự án khi bộ gõ đã thoát. Script biên dịch và chạy `bin\Tests.exe` trước khi tạo `bin\GoViet.exe`. Test cần phiên desktop Windows. Các chuỗi thử được phát lại bằng thông điệp vào Edit và RichEdit ẩn của chính tiến trình test, không gõ vào ứng dụng đang mở. Phép đo thời gian chỉ tính thuật toán, không tính Windows hay ứng dụng đích.

Các bước kiểm tra thủ công còn lại: trong tài liệu trống của Word, ô Excel ở chế độ F2, thư nháp Outlook và ô nhập trên Edge, thử cả hai ví dụ trên, gõ nhanh liên tiếp, xóa, đổi ô, Ctrl+Shift, Ctrl+Shift+phím mũi tên. Kiểm tra không mất chữ, không nhân đôi và không sửa nhầm từ trước. Chưa xác nhận các ứng dụng này bằng kiểm thử trực tiếp.

Tham khảo chức năng: [UniKey](https://www.unikey.org/) và [OpenKey](https://github.com/tuyenvm/OpenKey). Mã xử lý được viết riêng.
