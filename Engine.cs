using System;
using System.Collections.Generic;

// Each row is indexed by VNI tone number. Output is precomposed Unicode.
internal sealed class Engine
{
    const string Rows = "aáàảãạăắằẳẵặâấầẩẫậeéèẻẽẹêếềểễệiíìỉĩịoóòỏõọôốồổỗộơớờởỡợuúùủũụưứừửữựyýỳỷỹỵ";
    readonly bool vni;
    public Engine(bool vni) { this.vni = vni; Reset(); }
    public string Word { get; private set; }
    string raw = "";
    bool foreign, resync, deferred;
    enum Context { Neutral, English, Vietnamese }
    Context context;
    string pendingVietnamese, repeatedKeys;
    static readonly HashSet<string> English = new HashSet<string>((
        "hello hi hey world this that these those is are was were am be being have has had do does did " +
        "i you he she it we they my your our their his her its me him them us the a an and or but if as " +
        "to for from in on at by with of out about into up down can could will would should may must " +
        "how what where when why who which there here now then just also so too very not no yes ok " +
        "please thank thanks sorry welcome goodbye good morning afternoon evening night day today tomorrow week " +
        "love like want need know think see look read write work working make take get go going come let help " +
        "new old great nice best well first last next time more only all some any one two three " +
        "test tests testing book books software release update version code file open close save add edit delete " +
        "search send message email check meeting team project report review request issue error fix build " +
        "windows word excel office microsoft google gboard github english vietnamese keyboard typing text " +
        "computer phone online website web server data download install login password account system application " +
        "example simple quick brown fox jumps over lazy dog coffee school food free feel sleep street teacher increase " +
        "aaron aardvark saas hawaii feedback meeting meetings meet deep keep green tree screen speed " +
        "agree indeed sheet sweet cheese three tea weekend weeks see seen between " +
        "moon cool pool tool tools room soon zoo zoom balloon boot choose wood " +
        "address middle odd office offline offer effect different success access class pass glass missing " +
        "award awesome away draw law saw raw power low own owner follow slow show window " +
        "water watch wait walk wall way wind winter written wrong without within woman women " +
        "upload checkout outlook browser facebook youtube pizza jazz buzz " +
        "escape especially estimate estate essay essential establish " +
        "booking notebook bookstore bookshelf cookbook bedroom bathroom footwear screenshot spreadsheet " +
        "asset assets assistant assist assignment assign assert assess assume assure aspect ask answer " +
        "array arrow carry correct current mirror session miss kiss loss less boss mass moss press stress " +
        "possible possibility necessary pressure process express compress business successful effort staff " +
        "basic basis base case chosen use user users username usage useful usually reset rest west westward " +
        "core burst cost lost list least most post past host box mix six cursor disaster distance display " +
        "design desk describe destroy desktop history listen sister master fast taste paste waste easy east " +
        "artist asterisk asteroid cast castle share care card hard start short port sort form force forward " +
        "merge person performance information function input insert instance instead interest instructions " +
        "haste however result left visual visit position discuss district discover disk discount " +
        "service source question mouse board mistake push variable database entry unknown public profile " +
        "settings programming developer mobile content notification language storage page"
        ).Split(' '), StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> Standalone = new HashSet<string>(
        "test tests testing this is are of".Split(' '), StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> VietnameseCues = new HashSet<string>(
        "anh em con xin chao toi minh ngay hom nay trong khi dang cho mot nguoi tieng viet".Split(' '),
        StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> Prefixes = MakePrefixes();
    static HashSet<string> MakePrefixes()
    {
        var prefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string word in English)
            for (int i=1; i<word.Length; i++) prefixes.Add(word.Substring(0,i));
        return prefixes;
    }
    static bool ShortTone(string keys)
    {
        int n = keys.Length;
        if (n<2 || n>3 || "sfrxj".IndexOf(Lower(keys[n-1]))<0 || Index(keys[n-2])<0) return false;
        return n==2 || Array.IndexOf(Initials,keys.Substring(0,1).ToLowerInvariant())>=0;
    }
    static bool VietnameseContext(string word)
    {
        foreach (char c in word) if (c>127) return true;
        return VietnameseCues.Contains(word);
    }
    public void Reset()
    {
        Word = raw = "";
        pendingVietnamese = repeatedKeys = null;
        foreign = deferred = false;
        context = Context.Neutral;
    }
    public string Boundary(bool space)
    {
        string result = pendingVietnamese ?? Word;
        Reset();
        if (space && !vni) {
            if (English.Contains(result)) context = Context.English;
            else if (VietnameseContext(result)) context = Context.Vietnamese;
        }
        return result;
    }
    static char Lower(char c) { return char.ToLowerInvariant(c); }
    static char Case(char old, char c) { return char.IsUpper(old) ? char.ToUpperInvariant(c) : c; }
    static int Index(char c) { return Rows.IndexOf(Lower(c)); }
    static char Plain(char c)
    {
        int i = Index(c);
        return i < 0 ? Lower(c) : Rows[i - i % 6];
    }
    static char Root(char c)
    {
        switch (Plain(c)) {
            case 'ă': case 'â': return 'a';
            case 'ê': return 'e';
            case 'ô': case 'ơ': return 'o';
            case 'ư': return 'u';
            default: return Plain(c);
        }
    }
    static int Start(char[] w, int n)
    {
        int i = n;
        while (i > 0 && Index(w[i-1]) >= 0) i--;
        if (i == 1 && n > 2 && ((Lower(w[0]) == 'q' && Plain(w[1]) == 'u') ||
            (Lower(w[0]) == 'g' && Plain(w[1]) == 'i'))) i++;
        return i;
    }
    static int Target(char[] w, int first, int end)
    {
        for (int j = end-1; j >= first; j--)
            if (Plain(w[j]) == 'ê' || Plain(w[j]) == 'ơ') return j;
        if (end-first >= 3) return first+1;
        return end < w.Length ? end-1 : first;
    }
    static string Finish(char[] w, int tone)
    {
        int end = w.Length;
        while (end > 0 && Index(w[end-1]) < 0) end--;
        if (end == 0) return new string(w);
        int first = Start(w,end);
        for (int j = first; j < end; j++) {
            int t = Index(w[j]) % 6;
            if (tone < 0 && t > 0) tone = t;
            w[j] = Case(w[j], Plain(w[j]));
        }
        if (end < w.Length && end-first == 2 && Plain(w[first]) == 'u' && Plain(w[first+1]) == 'ơ')
            w[first] = Case(w[first], 'ư');
        if (tone > 0) {
            int pos = Target(w,first,end);
            w[pos] = Case(w[pos], Rows[Index(w[pos])+tone]);
        }
        return new string(w);
    }
    string Transform(char key)
    {
        char k = Lower(key);
        if (key == '\b') { resync = true; return Word.Length == 0 ? "" : Word.Substring(0,Word.Length-1); }
        if (Word.Length == 0) return !vni && k == 'w' ? Case(key,'ư').ToString() : key.ToString();
        char[] w = Word.ToCharArray();
        if (k == (vni ? '9' : 'd') && (Lower(w[0]) == 'd' || Lower(w[0]) == 'đ')) {
            bool undo = Lower(w[0]) == 'đ';
            resync = undo;
            w[0] = Case(w[0], undo ? 'd' : 'đ');
            return new string(w) + (undo ? key.ToString() : "");
        }
        if (k == (vni ? '0' : 'z')) {
            for (int j=0; j<w.Length; j++) w[j]=Case(w[j],Lower(w[j])=='đ'?'d':Root(w[j]));
            string cleared=new string(w);
            if (cleared!=Word) { resync = true; return cleared; }
        }
        int end = w.Length;
        while (end > 0 && Index(w[end-1]) < 0) end--;
        int first = Start(w,end);
        if (end > 0) {
            if (end-first==2 && Plain(w[first])=='ư' && Plain(w[first+1])=='o' && k!=(vni?'7':'w') && k!='o')
                w[first+1]=Case(w[first+1],'ơ');
            int tone = (vni ? "012345" : "zsfrxj").IndexOf(k);
            if (tone >= 0) {
                int old = 0;
                for (int j=first; j<end; j++) old = Math.Max(old,Index(w[j])%6);
                if (tone != old) return Finish(w,tone);
                if (tone != 0) { resync = true; return Finish(w,0)+key; }
            }
            int last=end-1;
            if (end-first>=2 && (vni ? k=='7' : k=='w') && Root(w[first])=='u') {
                if (Root(w[first+1])=='u' || Root(w[first+1])=='a') last=first;
                if (Root(w[first+1])=='o') last=first+1;
            }
            for (int j=last; j>=first; j--) {
                char root = Root(w[j]), shape = '\0';
                if ((vni ? k=='6' : k==root) && "aeo".IndexOf(root)>=0)
                    shape = root=='a' ? 'â' : root=='e' ? 'ê' : 'ô';
                if ((vni ? k=='8' : k=='w') && root=='a') shape='ă';
                if ((vni ? k=='7' : k=='w') && (root=='u' || root=='o')) shape=root=='u'?'ư':'ơ';
                if (shape=='\0') continue;
                bool undo = Plain(w[j])==shape;
                resync = undo;
                if (undo && !vni && shape=='ư' && raw.Length==1 && Lower(raw[0])=='w') return raw;
                int t = Index(w[j])%6;
                w[j]=Case(w[j], Rows[Index(undo ? root : shape)+t]);
                if (shape=='ơ' && j>first && Root(w[j-1])=='u' && !(first==2 && Lower(w[0])=='t' && Lower(w[1])=='h' && end==w.Length))
                    w[j-1]=Case(w[j-1],undo?'u':'ư');
                return Finish(w,-1)+(undo ? key.ToString() : "");
            }
        }
        if (!vni && k=='w' && end==0) return Word+Case(key,'ư');
        return Finish((new string(w)+key).ToCharArray(),-1);
    }
    public string Push(char key)
    {
        if (Word.Length>=32 && key!='\b') Reset();
        if (vni) return Compose(key);
        if (key=='\b') {
            repeatedKeys = null;
            if (!deferred && !foreign) return Compose(key);
            string shorter = Word.Substring(0,Word.Length-1);
            Context previous = context;
            Reset();
            context = previous;
            foreach (char c in shorter) Push(c);
            // Backspace is delivered natively: never change the remaining visible letters.
            if (Word!=shorter) {
                Word = raw = shorter;
                foreign = true;
            }
            return Word;
        }
        if (foreign) return Compose(key);
        if (repeatedKeys!=null) {
            // Repeated tone keys undo a mark at word end, but both letters belong in a longer word.
            foreign = true;
            Word = raw = repeatedKeys + key;
            repeatedKeys = null;
            return Word;
        }
        string candidate = raw + key;
        bool known = English.Contains(candidate);
        bool prefix = Prefixes.Contains(candidate);
        bool shortTone = ShortTone(candidate);
        bool english = known && (context==Context.English || Standalone.Contains(candidate) ||
            (context==Context.Neutral && !shortTone));
        bool hold = prefix && (context==Context.English || !shortTone || candidate.Length>=3 ||
            (!known && Lower(candidate[0])!='a'));
        if (context==Context.Vietnamese && !known && candidate.Length>=3 && !deferred)
            hold = false;
        if (known && !english) hold = false;
        if (context!=Context.Vietnamese && raw.Length>1 &&
            "aeo".IndexOf(Lower(key))>=0 && Lower(raw[raw.Length-1])==Lower(key))
            hold |= Array.IndexOf(Initials,raw.Substring(0,raw.Length-1).ToLowerInvariant())>=0;
        hold |= deferred && raw.IndexOf("x",StringComparison.OrdinalIgnoreCase)>=0;
        pendingVietnamese = null;
        bool secondSyllable = deferred && raw.Length>=3 && Index(key)>=0 &&
            Lower(raw[raw.Length-2])=='s' && "cpt".IndexOf(Lower(raw[raw.Length-1]))>=0 &&
            Index(raw[raw.Length-3])>=0;
        bool repeat = raw.Length>0 && "sfrxj".IndexOf(Lower(key))>=0 &&
            Lower(raw[raw.Length-1])==Lower(key);
        if (secondSyllable || (repeat && (prefix || known))) {
            foreign = true;
            deferred = false;
            return Word = raw = candidate;
        }
        if (english) {
            deferred = true;
            return Word = raw = candidate;
        }
        if (deferred) {
            string pending = raw;
            Word = raw = "";
            deferred = false;
            foreach (char c in pending) Compose(c);
        }
        Compose(key);
        if (hold && raw!=candidate) {
            deferred = true;
            return Word = raw = candidate;
        }
        if (repeat && resync && raw!=candidate) repeatedKeys = candidate;
        if (known && context==Context.Vietnamese &&
            Word!=candidate && !Plausible(Word,true)) {
            deferred = true;
            return Word = raw = candidate;
        }
        if (hold && !foreign && raw==candidate && Word!=raw) {
            pendingVietnamese = Word;
            deferred = true;
            Word = raw;
        }
        return Word;
    }
    string Compose(char key)
    {
        if (foreign) {
            Word = key=='\b' ? Word.Substring(0,Word.Length-1) : Word+key;
            if (Word.Length==0) Reset();
            return Word;
        }
        resync = false;
        Word = Transform(key);
        if (key=='\b' || resync) raw = Word; else raw += key;
        if (Word != raw && !Plausible(Word)) { Word = raw; foreign = true; }
        return Word;
    }
    static readonly string[] Initials = { "","b","c","ch","d","đ","g","gh","gi","h","k","kh","l","m","n","ng","ngh","nh","p","ph","q","qu","r","s","t","th","tr","v","x" };
    static readonly string[] Finals = { "","c","ch","m","n","ng","nh","p","t" };
    static readonly string[] Clusters = { "a","e","i","o","u","y","ai","ao","au","ay","eo","eu","ia","ie","iu","oa","oe","oi","oo","ua","ue","ui","uo","uy","ye","uu",
        "ieu","yeu","oai","oay","oeo","uai","uay","uoi","uou","uya","uye","uyu","ueu" };
    // False when the word cannot be a Vietnamese syllable, so it is typed as English.
    static bool Plausible(string word, bool complete=false)
    {
        char[] w = word.ToCharArray();
        int end = w.Length;
        while (end > 0 && Index(w[end-1]) < 0) end--;
        if (end == 0) return true;
        int first = Start(w,end);
        string initial = word.Substring(0,first).ToLowerInvariant();
        string fin = word.Substring(end).ToLowerInvariant();
        var roots = new System.Text.StringBuilder();
        int tone = 0;
        for (int j = first; j < end; j++) { roots.Append(Root(w[j])); tone = Math.Max(tone,Index(w[j])%6); }
        string cluster = roots.ToString();
        if (Array.IndexOf(Initials,initial) < 0 || Array.IndexOf(Clusters,cluster) < 0) return false;
        if (fin == "k") return Plain(w[first]) == 'ă' && cluster == "a";
        if (Array.IndexOf(Finals,fin) < 0) return false;
        if (complete && cluster=="oe" && Plain(w[first])=='ơ') return false;
        if (fin=="c" || fin=="ch" || fin=="p" || fin=="t")
            return tone==1 || tone==5 || (!complete && tone==0);
        return true;
    }
#if TEST
    public static IEnumerable<string> EnglishWords { get { return English; } }
    string prefix = "";
    public string Feed(char key)
    {
        if (key=='\b' && Word.Length==0) {
            if (prefix.Length>0) prefix=prefix.Substring(0,prefix.Length-1);
        } else if (char.IsLetter(key) || key=='\b' || (vni && char.IsDigit(key))) Push(key);
        else { prefix+=Boundary(key==' ')+key; }
        return prefix+Word;
    }
#endif
}
