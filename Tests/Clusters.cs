using System;

static class Clusters
{
    // Shape keys are deliberately placed both before and after final consonants.
    static readonly string[] Forms = {
        "aw|a8|ăắằẳẵặ", "aa|a6|âấầẩẫậ", "ee|e6|êếềểễệ", "oo|o6|ôốồổỗộ", "ow|o7|ơớờởỡợ", "uw|u7|ưứừửữự",
        "bawn|ba8n|băn|bắn|bằn|bẳn|bẵn|bặn", "canw|can8|căn|cắn|cằn|cẳn|cẵn|cặn",
        "daan|da6n|dân|dấn|dần|dẩn|dẫn|dận", "tana|tan6|tân|tấn|tần|tẩn|tẫn|tận",
        "been|be6n|bên|bến|bền|bển|bễn|bện", "lene|len6|lên|lến|lền|lển|lễn|lện",
        "tooi|to6i|tôi|tối|tồi|tổi|tỗi|tội", "congo|cong6|công|cống|cồng|cổng|cỗng|cộng",
        "mow|mo7|mơ|mớ|mờ|mở|mỡ|mợ", "tuw|tu7|tư|tứ|từ|tử|tữ|tự",
        "tieeng|tie6ng|tiêng|tiếng|tiềng|tiểng|tiễng|tiệng", "tiene|tien6|tiên|tiến|tiền|tiển|tiễn|tiện",
        "muoon|muo6n|muôn|muốn|muồn|muổn|muỗn|muộn", "nguoiw|nguoi7|ngươi|ngưới|người|ngưởi|ngưỡi|ngượi",
        "duowng|duo7ng|dương|dướng|dường|dưởng|dưỡng|dượng", "luongw|luong7|lương|lướng|lường|lưởng|lưỡng|lượng",
        "qua|qua|qua|quá|quà|quả|quã|quạ", "gia|gia|gia|giá|già|giả|giã|giạ",
        "gioiw|gioi7|giơi|giới|giời|giởi|giỡi|giợi", "thoa|thoa|thoa|thóa|thòa|thỏa|thõa|thọa",
        "hoan|hoan|hoan|hoán|hoàn|hoản|hoãn|hoạn", "thuy|thuy|thuy|thúy|thùy|thủy|thũy|thụy",
        "tuyene|tuyen6|tuyên|tuyến|tuyền|tuyển|tuyễn|tuyện", "ngoai|ngoai|ngoai|ngoái|ngoài|ngoải|ngoãi|ngoại",
        "cuuw|cuu7|cưu|cứu|cừu|cửu|cữu|cựu", "muaw|mua7|mưa|mứa|mừa|mửa|mữa|mựa"
    };
    public static void Run(Action<bool,string,string> check)
    {
        foreach (string row in Forms) {
            string[] p=row.Split('|');
            for (int i=0;i<6;i++) {
                string expected=p.Length==3 ? p[2][i].ToString() : p[i+2];
                for (int mode=0;mode<2;mode++) {
                    string keys=p[mode]+(i==0 ? "" : (mode==0 ? "_sfrxj" : "_12345")[i].ToString());
                    bool pending = mode==0 && (" aa aar aw ow ").Contains(" "+keys+" ");
                    if (pending) check(false,keys,keys);
                    string end = pending ? " " : "";
                    check(mode==1,keys+end,expected+end);
                    check(mode==1,keys.ToUpperInvariant()+end,expected.ToUpperInvariant()+end);
                }
            }
        }
    }
}
