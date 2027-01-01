using System;

public static class Editing
{
    public static void Run(Action<bool, string, string> check)
    {
        foreach (string word in Engine.EnglishWords) {
            for (int i=1; i<=word.Length; i++) {
                string part = "hello " + word.Substring(0,i);
                check(false,part,part=="hello cos" ? "hello có" : part);
            }
            check(false,"hello "+word+" ","hello "+word+" ");
        }
        check(false,"marry blurry parrot valley", "marry blurry parrot valley");
        check(false,"em cos", "em có");
        // No key follows when a chat message is sent with the mouse, so có must already be on screen.
        foreach (string lead in new [] { "", "ok ", "hello ", "em ", "ok, " }) {
            check(false,lead+"cos",lead+"có"); check(false,lead+"Cos",lead+"Có"); check(false,lead+"COS",lead+"CÓ");
            check(false,lead+"cos\r",lead+"có\r"); check(false,lead+"cos ",lead+"có ");
            string cost = lead=="em " ? "cót" : "cost";
            check(false,lead+"cost",lead+cost); check(false,lead+"cost ",lead+cost+" ");
            check(false,lead+"coss",lead+"cos"); check(false,lead+"cosf",lead+"cò"); check(false,lead+"cos\b",lead+"c");
            check(false,lead+"cos\bos",lead+"có"); check(false,lead+"cosmetic ",lead+"cosmetic ");
        }
        foreach (string word in new [] { "extension", "EXTERNAL", "ExTeNsIoN", "example", "export",
            "execute", "exercise", "extract", "explain", "extqwrsj", "next", "text", "texture",
            "fixed", "fox", "exit", "extraordinary", "exquisite" }) {
            for (int i=1; i<=word.Length; i++)
                check(false,word.Substring(0,i),word.Substring(0,i));
        }
        foreach (string word in ("Aaron Aardvark SaaS Hawaii feel see meet need green coffee week screen speed " +
            "book good look food cool moon Google add address middle odd award awesome draw power show now down " +
            "window offline feedback meeting balloon checkout zoom pizza jazz").Split(' ')) {
            for (int i=1; i<=word.Length; i++)
                check(false,word.Substring(0,i),word.Substring(0,i));
            check(false,word+" ",word+" ");
        }
        check(false,"the moon, right now, go down!", "the moon, right now, go down!");
        check(false,"hocj moon toans", "học môn toán");
        check(false,"cais now", "cái nơ");
        check(false,"Tooi thichs coffee vaf Google", "Tôi thích coffee và Google");
        check(false,"coffee\b\b\b\b\b\bbook", "book");
        check(false,"Tooi tieengs ddawng dduowngf", "Tôi tiếng đăng đường");
        check(false,"aaa eee ooo ddd", "aa ee oo dd");
        check(false,"aa ee oo dd aw ow uw w wa ", "â ê ô đ ă ơ ư ư ưa ");
        check(true,"aa ee oo dd aw ow uw w", "aa ee oo dd aw ow uw w");
        check(false,"geek beekeeper boombox", "geek beekeeper boombox");
        check(false,"Tooi meet", "Tôi meet");
        check(false,"Tooi power", "Tôi power");
        check(false,"Tooi ddang hocj moon toans", "Tôi đang học môn toán");
        foreach (string word in "este Este ESTE esteem ester estero estimate estate escape especially essay essential".Split(' ')) {
            for (int i=1; i<=word.Length; i++)
                check(false,word.Substring(0,i),word.Substring(0,i));
            check(false,word+" ",word+" ");
        }
        foreach (string word in ("data these those does here there more user users use reset list cost lost host " +
            "rest post west cursor core basic chosen session carry current correct boss mass pressure " +
            "arrow assert assess assign assist assume assure asset possible success access class " +
            "ASSET Address Assistant stress pressing array mirror error").Split(' ')) {
            check(false,word+" ",word+" ");
            check(false,"hello "+word+" ", "hello "+word+" ");
        }
        foreach (string sentence in new [] { "this is his first assignment", "she has more data",
            "hello as if or us her", "please reset user password", "the box is six",
            "hello array assistant", "hello unknown", "hello data entry" }) {
            for (int i=1; i<=sentence.Length; i++)
                check(false,sentence.Substring(0,i),sentence.Substring(0,i));
        }
        check(false,"test, tieengs Vieetj", "test, tiếng Việt");
        check(false,"array\b\b\b\b\btooi", "tôi");
        check(false,"hello thisch", "hello thích");
        check(false,"es est ese eets", "é ét ế ết");
        check(false,"este\b ", "ét ");
        check(false,"este, tieengs Vieetj", "este, tiếng Việt");
        check(false,"hello este", "hello este");
        check(true,"este e1", "este é");
        check(false,"ex ", "ẽ ");
        check(false,"besn", "bén");
        check(false,"best last must test software", "best last must test software");
        check(false,"hello execute", "hello execute");
        check(false,"EX, tex! nex?", "Ẽ, tẽ! nẽ?");
        check(false,"ext\b ", "ẽ ");
        check(false,"ex\bs", "es");
        check(false,"ex\bs ", "é ");
        check(false,"extension, tieengs Vieetj", "extension, tiếng Việt");
        check(false,"extwfsjx. chaof", "extwfsjx. chào");
        check(true,"extension e4", "extension ẽ");
        const string phrase = "Hello world this is a test of software book release next week";
        for (int i=1; i<=phrase.Length; i++) {
            string part=phrase.Substring(0,i);
            check(false,part,part);
        }
        check(false,"test TEST Test", "test TEST Test");
        check(false,"testing, tests", "testing, tests");
        check(false,"this is a test", "this is a test");
        check(false,"thisch", "thích");
        check(false,"hello too\bi", "hello toi");
        check(false,"Tooi love you, tieengs Vieetj!", "Tôi love you, tiếng Việt!");
        check(false,"hello tooi chaof banj", "hello tôi chào bạn");
        check(false,"hello book\b\b\b\btest", "hello test");
        check(false,"hello, as tes sof boo ", "hello, á té sò bô ");
        check(true,"hello test a1", "hello test á");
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
            { "qusa", "quá" }, { "quns\ba", "quá" }, { "qusn\ba", "quá" }, { "quns\bas", "quas" }, { "tuns\bas", "tuas" },
            { "vuasn\b ", "vúa " }, { "choasn\b ", "chóa " }, { "ddee\bee", "đê" }, { "tee", "tê" }, { "bee", "bê" }, { "teen", "tên" },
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
            { "dd", "đ" }, { "oo", "ô" }, { "ee", "ê" },
            { "release", "release" }, { "please", "please" }, { "teacher", "teacher" },
            { "increase", "increase" }, { "feel", "feel" }, { "sleep", "sleep" },
            { "Release", "Release" }, { "RELEASE", "RELEASE" }, { "book", "book" },
            { "next", "next" }, { "street", "street" }, { "github", "github" },
            { "release me", "release me" }, { "release\b\b", "relea" },
            { "ddawks", "đắk" }, { "kyss", "kys" },
            { "w ", "ư " }, { "ww", "w" }, { "WW", "W" }, { "Ww", "W" },
            { "wwa", "wa" }, { "uw", "ư" },
            { "uww", "uw" }, { "tuww", "tuw" }, { "wa ", "ưa " }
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
