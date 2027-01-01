# Gõ Việt

Bộ gõ tiếng Việt nhỏ gọn cho Windows, hỗ trợ Telex và VNI. Toàn bộ mã là C# 5 trên .NET Framework 4.x, biên dịch bằng `csc.exe` có sẵn trong Windows, không cần NuGet hay Visual Studio.

*A small Vietnamese input method for Windows (Telex and VNI), written in C# 5 for .NET Framework 4.x. No installer, no dependencies.*

## Tải về

[Tải GoViet.exe bản mới nhất](https://github.com/FakerHecker/typing_vietnamese/releases/latest/download/GoViet.exe) (khoảng 60 KB), hoặc xem các phiên bản và ghi chú thay đổi ở [Releases](https://github.com/FakerHecker/typing_vietnamese/releases).

Cần Windows có .NET Framework 4.x (Windows 10 và 11 có sẵn). Mở file là chạy, không cần cài đặt, không cần quyền quản trị và không tự chạy cùng Windows. File chưa có chữ ký số nên SmartScreen có thể cảnh báo: bấm **More info** rồi **Run anyway**, hoặc tự biên dịch từ mã nguồn như hướng dẫn bên dưới.

Trước khi gõ:

1. Chọn bàn phím English (United States) US bằng Windows + Space.
2. Thoát hẳn UniKey, OpenKey, EVKey hoặc bộ gõ khác, nếu không mỗi phím sẽ bị xử lý hai lần (ví dụ ra `dâú` thay vì `dấu`).
3. Tìm biểu tượng **V** cạnh đồng hồ. Nếu không thấy, mở vùng biểu tượng ẩn.

Gõ thử `Tooi yeeu tieengs Vieetj!` sẽ ra **Tôi yêu tiếng Việt!**.

## Sử dụng

- Bấm trái biểu tượng, hoặc nhấn rồi thả Ctrl + Shift, để chuyển giữa **V** (tiếng Việt) và **E** (gõ nguyên phím). Nếu Windows cũng đổi bố trí bàn phím khi nhấn tổ hợp này, hãy dùng chuột.
- Bấm phải biểu tượng để chọn Telex, VNI hoặc thoát. Mỗi lần mở, ứng dụng dùng Telex.
- Dùng chế độ E khi gõ mật khẩu, mã nguồn, đường dẫn hoặc đoạn tiếng Anh dài. Bộ gõ bỏ qua ô mật khẩu chuẩn của Windows, nhưng không phải ứng dụng nào cũng đánh dấu ô mật khẩu.

### Bảng phím

| | Telex | VNI |
|---|---|---|
| Sắc, huyền, hỏi, ngã, nặng | `s f r x j` | `1 2 3 4 5` |
| â ă ê ô ơ ư đ | `aa aw ee oo ow uw dd` | `a6 a8 e6 o6 o7 u7 d9` |
| Bỏ dấu trong từ đang gõ | `z` | `0` |
| Ví dụ **đường** | `dduowngf` | `d9uo7ng2` |

Dấu đặt theo kiểu **hòa**, **thúy**.

- Gõ nhầm dấu thì gõ tiếp dấu đúng: `tatfs` ra **tát**.
- Backspace xóa một chữ hiển thị. Nếu chữ vừa xóa là chữ gõ nhầm làm từ mất dấu, dấu trở lại ở phím tiếp theo: `tieengsl`, Backspace, Space ra **tiếng**. Nếu xóa xong mà dấu nằm lệch, ví dụ `vuasn`, Backspace, thì Space hoặc dấu câu đặt lại thành **vúa**.
- Phím bỏ dấu lặp liền nhau sẽ hoàn tác: `aaa` ra **aa**, `xooong` ra **xoong**.
- Với VNI, chữ số đứng đầu từ là số thường: `1ca6y` ra **1cây**.

### Gõ lẫn tiếng Anh (Telex)

Bộ gõ có một danh sách từ tiếng Anh ngoại tuyến và nhớ ngôn ngữ của từ vừa gõ, nên nhiều câu trộn hai thứ tiếng không cần chuyển chế độ:

- `Hello world this is a test` giữ nguyên. `Tooi love you` ra **Tôi love you**.
- Sau một từ tiếng Anh, từ tiếp theo được giữ nguyên nếu còn khớp danh sách. Gõ `tooi` thì bộ gõ chuyển lại thành **tôi**.
- `the moon` giữ nguyên, `hocj moon` ra **học môn**: khi từ trước có dấu tiếng Việt, bộ gõ ưu tiên cách ghép tiếng Việt. Từ không dấu nhưng đúng âm tiết tiếng Việt cũng tính, nên `hai moon` ra **hai môn**. Dấu câu xóa ngữ cảnh này, trừ dấu gạch nối: `oo-too` ra **ô-tô**.
- Với tiền tố mơ hồ, bộ gõ chờ phím tiếp theo chứ không đoán theo thời gian. `ex` hiện **ex**; gõ tiếp thành `extension` thì giữ nguyên, nhấn Space, Enter, Tab hoặc dấu câu ngay sau `ex` thì ra **ẽ**. Tương tự, `bes` + Space ra **bé**, còn `best` giữ nguyên. Riêng `cos` hiện **có** ngay, gõ tiếp `t` thì trở lại `cost`.
- `aa`, `aw`, `ow`, `w` có thể hiện nguyên phím đến hết từ: `aa` + Space ra **â**, `Aaron` giữ nguyên. `coffee` không mất chữ **f** thứ hai.
- `as` và `six` gõ riêng ra **á** và **sĩ**, nhưng `hello as` và `the six` giữ nguyên. Từ đầu câu hoặc từ ngoài danh sách vẫn có thể bị thêm dấu; `test`, `taxi`, `virus`, `sofa`, `visa` luôn được giữ nguyên. `this` ra **thí** khi đứng sau từ tiếng Việt, các chỗ khác giữ nguyên.
- Ở đầu câu, `moon`, `this`, `too`, `these`, `there`, `last`, `rest` chờ từ tiếp theo: `Moon hocj` thành **Môn học**, `Moon light` giữ nguyên.
- Muốn chọn hẳn một nghĩa: `mono` ra **môn**, `mooon` ra **moon**; `thiss` ra **thí**; `bus` ra **bú**, `buss` ra **bus**, riêng `xe bus` giữ nguyên.

Kết thúc từ trước khi di chuyển con trỏ hoặc đổi cửa sổ.

## Giới hạn

- Chỉ nhận phím từ bàn phím vật lý với bố trí US. Đây là bộ gõ dùng hook bàn phím, chưa phải bộ gõ TSF.
- Trên thanh địa chỉ trình duyệt, nếu Backspace chỉ xóa phần gợi ý bôi đen thì bộ gõ vẫn tính là đã xóa một chữ; hãy gõ lại từ đó.
- Ứng dụng có vùng nhập riêng, tự hoàn thành ngoài trình duyệt (như ô Excel), chạy với quyền cao hơn, phiên điều khiển từ xa hoặc chặn phím tổng hợp có thể nhận sai chữ.
- Bộ gõ không đọc lại văn bản đã có. Muốn sửa dấu sau khi di chuyển con trỏ, hãy gõ lại cả từ.
- Chưa kiểm thử trực tiếp trên Word, Excel, Outlook hay Edge. Test tự động chỉ dùng ô Edit và RichEdit của Windows.

## Quyền riêng tư

Bộ gõ chỉ giữ từ đang gõ và ngôn ngữ của từ trước trong RAM. Không ghi nhật ký phím, không dùng clipboard, không kết nối mạng.

## Biên dịch từ mã nguồn

```cmd
git clone https://github.com/FakerHecker/typing_vietnamese.git
cd typing_vietnamese
build.cmd
bin\GoViet.exe
```

`build.cmd` dùng `csc.exe` đi kèm .NET Framework, chạy bộ test trước và chỉ tạo `bin\GoViet.exe` khi test qua.

## Đóng góp

Cấu trúc mã và luồng xử lý phím nằm trong [ARCHITECTURE.md](ARCHITECTURE.md). Khi gửi thay đổi:

- Giữ mã tương thích C# 5 và .NET Framework 4.x, không thêm phụ thuộc ngoài.
- Không lưu, ghi log hoặc truyền phím người dùng.
- Thêm ca hồi quy vào `Tests/` cho mỗi lỗi sửa hoặc quy tắc gõ mới, rồi chạy `build.cmd` (thoát Gõ Việt trước khi build).

Test cần phiên desktop Windows. Các chuỗi thử được phát vào ô Edit và RichEdit ẩn trong chính tiến trình test, không gõ vào ứng dụng đang mở. Kết quả này không thay cho thử thủ công trên Office.

Nếu sửa phần xử lý phím, nên thử tay trong Word, Excel (chế độ F2), Outlook và Edge: gõ nhanh, xóa, đổi ô, Ctrl + Shift, Ctrl + Shift + phím mũi tên. Kiểm tra không mất chữ, không nhân đôi và không sửa nhầm từ trước.

## Tham khảo

Hành vi gõ tham khảo [UniKey](https://www.unikey.org/) và [OpenKey](https://github.com/tuyenvm/OpenKey). Mã xử lý được viết riêng.

## Giấy phép

[MIT](LICENSE).
