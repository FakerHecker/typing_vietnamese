using System;
using System.Collections.Generic;

// Types every rime in the ways people actually type it, including slips and corrections.
static class Syllables
{
    // An apostrophe stands before the vowel that carries the tone. Independent of Engine.Rimes.
    const string Rimes =
        "'a 'ac 'ach 'am 'an 'ang 'anh 'ap 'at 'ai 'ao 'au 'ay 'e 'ec 'em 'en 'eng 'ep 'et 'eo 'i " +
        "'ich 'im 'in 'inh 'ip 'it 'ia 'iu i'êc i'êm i'ên i'êng i'êp i'êt i'êu 'o 'oc 'om 'on 'ong 'op 'ot " +
        "'oa o'ac o'ach o'am o'an o'ang o'anh o'ap o'at o'ai o'ao o'ay 'oe o'en o'et o'eo 'oi o'oc o'ong o'ăc o'ăm o'ăn " +
        "o'ăng o'ăt 'u 'uc 'um 'un 'ung 'up 'ut 'ua 'ui 'uy u'ych u'yn u'ynh u'yt u'ya u'yu uy'ên uy'êt u'ân u'âng " +
        "u'ât u'ây u'ê u'êch u'ênh u'ôc u'ôm u'ôn u'ông u'ôt u'ôi u'ơ 'y y'êm y'ên y'êng y'êt y'êu 'âc 'âm 'ân 'âng " +
        "'âp 'ât 'âu 'ây 'ê 'êch 'êm 'ên 'êng 'ênh 'êp 'êt 'êu 'ô 'ôc 'ôm 'ôn 'ông 'ôp 'ôt 'ôi 'ăc " +
        "'ăm 'ăn 'ăng 'ăp 'ăt 'ơ 'ơm 'ơn 'ơp 'ơt 'ơi 'ư 'ưc 'ưm 'ưn 'ưng 'ưt 'ưa 'ưi 'ưu ư'ơc ư'ơm " +
        "ư'ơn ư'ơng ư'ơp ư'ơt ư'ơi ư'ơu";
    static readonly string[] Initials = { "b","ch","d","đ","g","h","kh","l","m","n","ng","nh","ph","r","s","t","th","tr","v","x" };
    const string Toned = "aáàảãạăắằẳẵặâấầẩẫậeéèẻẽẹêếềểễệiíìỉĩịoóòỏõọôốồổỗộơớờởỡợuúùủũụưứừửữựyýỳỷỹỵ";

    static string Keys(string text, bool vni)
    {
        var keys = new System.Text.StringBuilder();
        foreach (char c in text) {
            int i = "âăêôơưđ".IndexOf(c);
            if (i<0) keys.Append(c);
            else keys.Append("aaeooud"[i]).Append((vni ? "6866779" : "aweowwd")[i]);
        }
        return keys.ToString();
    }
    static string Bare(string text)
    {
        foreach (string pair in "âa ăa êe ôo ơo ưu đd".Split(' ')) text=text.Replace(pair[0],pair[1]);
        return text;
    }
    static IEnumerable<string> Orders(string initial, string vowels, string final, int tone, bool vni)
    {
        string i=Keys(initial,vni), v=Keys(vowels,vni), t=tone==0 ? "" : (vni ? "12345" : "sfrxj")[tone-1].ToString();
        if (vowels=="oo" && !vni) v="ooo";
        yield return i+v+final+t;
        yield return i+v+t+final;
        string slip = final=="l" ? "b" : "l";
        if (vowels!="oo") {
            // A wrong letter, then Backspace, at the end and inside the syllable.
            yield return i+v+final+t+slip+"\b";
            yield return i+v+t+slip+"\b"+final;
        }
        if (final!="") yield return i+v+final+t+"\b"+final[final.Length-1];
        if (tone!=0) {
            // The wrong tone key first, then the right one.
            for (int wrong=1; wrong<=5; wrong++)
                if (wrong!=tone) yield return i+v+final+(vni ? "12345" : "sfrxj")[wrong-1]+t;
            if (vowels.Length>1 && vowels!="oo") yield return i+Keys(vowels.Substring(0,1),vni)+t+Keys(vowels.Substring(1),vni)+final;
        }
        if (vowels.Contains("ươ")) {
            string w = vni ? "7" : "w", tail=vowels.Substring(2);
            yield return i+"uo"+w+tail+final+t;
            yield return i+"uo"+tail+final+w+t;
            yield return i+"uo"+tail+final+t+w;
            if (tail+final!="") yield return i+"u"+w+"o"+tail+final+t;
        } else {
            string bare=Bare(vowels);
            int at=-1, marks=0;
            for (int j=0; j<bare.Length; j++) if (bare[j]!=vowels[j]) { at=j; marks++; }
            if (marks==1) {
                string shape=Keys(vowels.Substring(at,1),vni).Substring(1);
                yield return i+bare+final+shape+t;
                yield return i+bare+final+t+shape;
                yield return i+bare+t+shape+final;
            }
        }
    }
    public static void Run(Action<bool,string,string> check)
    {
        int n=0;
        foreach (string rime in Rimes.Split(' ')) {
            string plain=rime.Replace("'","");
            int end=plain.Length, mark=rime.IndexOf('\'');
            while ("cmnpthg".IndexOf(plain[end-1])>=0) end--;
            string vowels=plain.Substring(0,end), final=plain.Substring(end);
            bool stop = final=="c" || final=="ch" || final=="p" || final=="t";
            for (int tone=0; tone<6; tone++) {
                if (stop && tone!=1 && tone!=5) continue;
                string initial = vowels[0]=='y' && plain!="y" ? "" : plain=="uơ" ? new [] { "h","kh","th" }[tone%3] :
                    Initials[n++%Initials.Length];
                char[] word=(initial+plain).ToCharArray();
                int at=initial.Length+mark;
                word[at]=Toned[Toned.IndexOf(word[at])+tone];
                string expected=new string(word);
                for (int mode=0; mode<2; mode++)
                    foreach (string keys in Orders(initial,vowels,final,tone,mode==1)) {
                        check(mode==1,"ddi ".Replace("dd",mode==1 ? "d9" : "dd")+keys+" ","đi "+expected+" ");
                        check(mode==1,(mode==1 ? "D9I " : "DDI ")+keys.ToUpperInvariant()+"\r","ĐI "+expected.ToUpperInvariant()+"\r");
                    }
            }
        }
        foreach (string row in new [] {
            // Rimes whose last o is not a circumflex for the first; u that must stay plain.
            "khoeof khoèo", "ngoaos ngoáo", "ngoeor ngoẻo", "huow huơ", "khuow khuơ", "huowu hươu", "huowng hương",
            "huwow hươ", "thuowix thưỡi", "xooong xoong", "sooocs soóc", "booong boong",
            // English words that used to lose or gain letters.
            "beeper beeper", "mongoose mongoose", "performer performer", "horseshit horseshit", "disastrous disastrous",
            "music music", "maria maria", "iran iran", "amazon amazon", "horizon horizon", "swap swap", "await await",
            "sweeper sweeper", "taxi taxi", "sofa sofa", "virus virus", "mary mary", "paris paris", "dvd dvd", "gifa già", "qufa quà", "gifeeng giềng",
            "parts parts", "gifts gifts", "www www" }) {
            string[] p=row.Split(' ');
            check(false,"ddi "+p[0]+" ","đi "+p[1]+" ");
            for (int cut=1; cut<p[1].Length && p[0]==p[1]; cut++)
                check(false,p[0].Substring(0,cut)+"l\b"+p[0].Substring(cut)+" ",p[1]+" ");
        }
        check(false,"www.google.com","www.google.com");
        check(false,"cos\r","có\r"); check(false,"cos\t","có\t"); check(false,"cos1","có1");
        check(false,"Its nhaats","Ít nhất"); check(false,"kyf thi this sinh","kỳ thi thí sinh");
        check(false,"xe oo-too ","xe ô-tô "); check(false,"hai moon ","hai môn "); check(false,"ddi  moon ","đi  môn ");
        check(false,"hello  as ","hello  as "); check(false,"this is ","this is ");
        // The language of an ambiguous word follows the next word.
        check(false,"Moon hocj","Môn học"); check(false,"moon toans ","môn toán "); check(false,"moon ","moon ");
        check(false,"mooon ","moon "); check(false,"mono ","môn "); check(false,"moon light","moon light");
        check(false,"These nayf","Thế này"); check(false,"This nghieemj","Thí nghiệm"); check(false,"This sinh ","Thí sinh ");
        check(false,"thiss","thí"); check(false,"this is","this is"); check(false,"moon ho\b\b\b\bn","moon");
        check(false,"moon hocj\b\b\b\b\bs","môs"); check(false,"moon.hocj","moon.học"); check(false,"now tooi","now tôi");
        check(false,"xe bus ","xe bus "); check(false,"bus ","bú "); check(false,"buss ","bus "); check(false,"visa ","visa ");
        // Backspace removes exactly one visible letter; the marks return with the next key.
        check(false,"tieengsl\b","tieengs"); check(false,"tieengsl\b\b\b\b\b\b\b\b",""); check(false,"tieengsl\b ","tiếng ");
        check(true,"tie61ngl\b","tie61ng"); check(true,"tie61ngl\b ","tiếng "); check(true,"tie61l\bng","tiếng");
        check(true,"1ca6y 20nga2y","1cây 20ngày"); check(true,"123 45","123 45");
    }
}
