using System;

public static class Editing
{
    public static void Run(Action<bool, string, string> check)
    {
        string[,] telex = {
            { "xin chao", "xin chao" },
            { "xin chaof", "xin chào" },
            { "camr own", "cảm ơn" },
            { "tieengs vieetj", "tiếng việt" },
            { "vieetj nam", "việt nam" },
            { "chaof banj", "chào bạn" },
            { "tooi yeeu banj", "tôi yêu bạn" },
            { "hom nay trowif ddejp", "hom nay trời đẹp" },
            { "moojt hai ba", "một hai ba" },
            { "banh mi", "banh mi" },
            { "banhs mif", "bánh mì" },
            { "caf phee", "cà phê" },
            { "ca phees", "ca phế" },
            { "con meof", "con mèo" },
            { "con chos", "con chó" },
            { "nguowif vieetj", "người việt" },
            { "truowfng hocj", "trường học" },
            { "que huowng", "que hương" },
            { "xin looxi", "xin lỗi" },
            { "ta(m", "ta(m" },
            { "as", "á" }, { "af", "à" }, { "ar", "ả" },
            { "ax", "ã" }, { "aj", "ạ" }, { "asf", "à" },
            { "afs", "á" }, { "asr", "ả" }, { "asx", "ã" },
            { "asj", "ạ" }, { "asz", "a" }, { "aaz", "a" },
            { "awz", "a" }, { "ddz", "d" },
            { "aas", "ấ" }, { "asa", "ấ" }, { "aws", "ắ" },
            { "asw", "ắ" }, { "ees", "ế" }, { "ese", "ế" },
            { "oos", "ố" }, { "oso", "ố" }, { "ows", "ớ" },
            { "osw", "ớ" }, { "uws", "ứ" }, { "usw", "ứ" },
            { "quas", "quá" }, { "quaf", "quà" },
            { "giar", "giả" }, { "gias", "giá" },
            { "uow", "ươ" }, { "uowf", "ườ" },
            { "uows", "ướ" }, { "uowj", "ượ" },
            { "hoaf", "hòa" }, { "thusy", "thúy" },
            { "as\b", "" }, { "ab\b", "a" },
            { "aas\b", "" }, { "abc\b\b", "a" },
            { "chaof, banj!", "chào, bạn!" },
            { "as. af?", "á. à?" }, { "xin\b!", "xi!" },
            { "ddif", "đì" }, { "ddaay", "đây" },
            { "tots", "tót" }, { "khoong", "không" },
            { "muwa", "mưa" }, { "nuowcs", "nước" },
            { "nhaf", "nhà" }, { "ngayf", "ngày" },
            { "123", "123" }, { "a, b.", "a, b." },
            { "\b", "" }, { "a\b\b", "" },
            { "a\bb", "b" }, { "a b\b", "a " },
            { "dd", "đ" }, { "oo", "ô" }, { "ee", "ê" }
        };
        string[,] vni = {
            { "xin cha2o", "xin chào" }, { "ca3m o7n", "cảm ơn" },
            { "tie6ng1 vie6t5", "tiếng việt" }, { "vie6t5 nam", "việt nam" },
            { "cha2o ba5n", "chào bạn" }, { "to6i ye6u ba5n", "tôi yêu bạn" },
            { "mo6t5 hai ba", "một hai ba" }, { "ba1nh mi2", "bánh mì" },
            { "con me2o", "con mèo" }, { "con cho1", "con chó" },
            { "ngu7o7i2 vie6t5", "người việt" }, { "xin lo6i4", "xin lỗi" },
            { "a1", "á" }, { "a2", "à" }, { "a3", "ả" },
            { "a4", "ã" }, { "a5", "ạ" }, { "a12", "à" },
            { "a21", "á" }, { "a13", "ả" }, { "a14", "ã" },
            { "a15", "ạ" }, { "a10", "a" }, { "a60", "a" },
            { "a80", "a" }, { "d90", "d" },
            { "a61", "ấ" }, { "a16", "ấ" }, { "a81", "ắ" },
            { "a18", "ắ" }, { "e61", "ế" }, { "e16", "ế" },
            { "o61", "ố" }, { "o16", "ố" }, { "o71", "ớ" },
            { "o17", "ớ" }, { "u71", "ứ" }, { "u17", "ứ" },
            { "qua1", "quá" }, { "qua2", "quà" },
            { "gia3", "giả" }, { "gia1", "giá" },
            { "u7o7", "ươ" }, { "u7o72", "ườ" },
            { "u7o71", "ướ" }, { "u7o75", "ượ" },
            { "hoa2", "hòa" }, { "thu1y", "thúy" },
            { "a1\b", "" }, { "ab\b", "a" },
            { "a61\b", "" }, { "abc\b\b", "a" },
            { "cha2o, ba5n!", "chào, bạn!" },
            { "a1. a2?", "á. à?" }, { "xin\b!", "xi!" },
            { "d9i2", "đì" }, { "d9a6y", "đây" },
            { "kho6ng", "không" }, { "mu7a", "mưa" },
            { "nu7o7c1", "nước" }, { "nha2", "nhà" },
            { "ngay2", "ngày" }, { "a, b.", "a, b." },
            { "\b", "" }, { "a\b\b", "" },
            { "a\bb", "b" }, { "a b\b", "a " },
            { "d9", "đ" }, { "o6", "ô" }, { "e6", "ê" }
        };
        for (int i = 0; i < telex.GetLength(0); i++)
            check(false, telex[i, 0], telex[i, 1]);
        for (int i = 0; i < vni.GetLength(0); i++)
            check(true, vni[i, 0], vni[i, 1]);
    }
}
