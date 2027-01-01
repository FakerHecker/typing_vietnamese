using System;
using System.Collections.Generic;

// Each row is indexed by VNI tone number. Output is precomposed Unicode.
internal sealed class Engine
{
    const string Rows = "aáàảãạăắằẳẵặâấầẩẫậeéèẻẽẹêếềểễệiíìỉĩịoóòỏõọôốồổỗộơớờởỡợuúùủũụưứừửữựyýỳỷỹỵ";
    readonly bool vni;
    public Engine(bool vni) { this.vni = vni; Reset(); }
    public string Word { get; private set; }
    // The previous word and its space while its language is still open: "moon " becomes "môn " before "học".
    public string Lead { get; private set; }
    string raw = "", leadVietnamese, last;
    bool foreign, resync, deferred, literal;
    enum Context { Neutral, English, Vietnamese }
    Context context;
    string pendingVietnamese, repeatedKeys, retone;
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
    // Loanwords and names common in Vietnamese text, kept in every context.
    static readonly HashSet<string> Loanwords = new HashSet<string>(
        "taxi virus sofa visa mary paris".Split(' '), StringComparer.OrdinalIgnoreCase);
    // Listed English words that are revised when the next word turns out to be Vietnamese.
    static readonly HashSet<string> Revisable = new HashSet<string>(
        "moon this too these there last rest".Split(' '), StringComparer.OrdinalIgnoreCase);
    // Listed English words whose keys more often open a Vietnamese sentence: ít, ơn.
    static readonly HashSet<string> VietnameseFirst = new HashSet<string>(
        "its own tee bee lee".Split(' '), StringComparer.OrdinalIgnoreCase);
    // Prefixes of listed English words shown in Vietnamese at once: có is far more common than cost, and a
    // message sent with the mouse never reaches Boundary. The next key still restores "cost".
    static readonly HashSet<string> ShownAtOnce = new HashSet<string>(
        "cos tee bee lee".Split(' '), StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> VietnameseCues = new HashSet<string>(
        "anh em con xin chao toi minh ngay hom nay sinh trong khi dang cho mot nguoi tieng viet".Split(' '),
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
    static bool VietnameseContext(string word, Context previous)
    {
        foreach (char c in word) if (c>127) return true;
        return VietnameseCues.Contains(word) || (previous!=Context.English &&
            !English.Contains(word) && Plausible(word,true));
    }
    public void Reset()
    {
        Word = raw = Lead = "";
        pendingVietnamese = repeatedKeys = retone = leadVietnamese = last = null;
        foreign = deferred = literal = false;
        context = Context.Neutral;
    }
    // VNI digits are commands only after a letter; "1ca6y" starts with a plain 1.
    public bool Accepts(char key)
    {
        return char.IsLetter(key) || (vni && Word.Length>0 && key>='0' && key<='9');
    }
    public string Boundary(char key)
    {
        // Backspace is native, so a tone it leaves behind ("vuá" from "vúan") moves back when the word ends.
        if (resync && !foreign && !deferred && Word.Length>0 && Plausible(Word,true)) {
            string moved = Finish(Word.ToCharArray(),-1);
            if (moved!=Word) Word = raw = moved;
        }
        string result = pendingVietnamese ?? Word;
        Context previous = context;
        if (leadVietnamese!=null && (result!=Word || VietnameseCues.Contains(result)))
            Lead = leadVietnamese;
        string before = Lead;
        Reset();
        if (key==' ' && !vni && previous==Context.Neutral && Revisable.Contains(result)) {
            foreach (char c in result) Compose(c);
            string vietnamese = Word+key;
            Reset();
            Lead = result+key;
            leadVietnamese = vietnamese;
        }
        if (key==' ') last = result;
        if (!vni && (key==' ' || key=='-')) {
            if (result.Length==0) context = previous;
            else if (key==' ' && English.Contains(result)) context = Context.English;
            else if (VietnameseContext(result,previous)) context = Context.Vietnamese;
        }
        return before+result;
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
        // Include the i of gi and the u of qu: a tone typed there moves on, as in gifa, qufa.
        for (int j = first>0 && Index(w[first-1])>=0 ? first-1 : first; j < end; j++) {
            int t = Index(w[j]) % 6;
            if (tone < 0 && t > 0) tone = t;
            w[j] = Case(w[j], Plain(w[j]));
        }
        if ((end-first > 2 || (end < w.Length && end-first == 2)) && Plain(w[first]) == 'u' && Plain(w[first+1]) == 'ơ')
            w[first] = Case(w[first], 'ư');
        if (tone > 0) {
            int pos = Target(w,first,end);
            w[pos] = Case(w[pos], Rows[Index(w[pos])+tone]);
        }
        return new string(w);
    }
    // huơ, khuơ and thuở keep a plain u while the syllable is open; hương and thương do not.
    static bool OpenUo(char[] w, int first)
    {
        string initial = new string(w,0,first).ToLowerInvariant();
        return initial=="h" || initial=="kh" || initial=="th";
    }
    string Transform(char key)
    {
        char k = Lower(key);
        if (key == '\b') { resync = true; return Word.Length == 0 ? "" : Word.Substring(0,Word.Length-1); }
        if (Word.Length == 0) return !vni && k == 'w' ? Case(key,'ư').ToString() : key.ToString();
        char[] w = Word.ToCharArray();
        int end = w.Length;
        while (end > 0 && Index(w[end-1]) < 0) end--;
        if (k == (vni ? '9' : 'd') && (Lower(w[0]) == 'd' || Lower(w[0]) == 'đ') && (end > 0 || w.Length == 1)) {
            bool undo = Lower(w[0]) == 'đ';
            resync = undo;
            w[0] = Case(w[0], undo ? 'd' : 'đ');
            return new string(w) + (undo ? key.ToString() : "");
        }
        if (k == (vni ? '0' : 'z')) {
            for (int j=0; j<w.Length; j++) w[j]=Case(w[j],Lower(w[j])=='đ'?'d':Root(w[j]));
            string cleared=new string(w);
            if (cleared!=Word) return cleared;
        }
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
                char[] unshaped = (char[])w.Clone();
                bool undo = Plain(w[j])==shape;
                resync = undo;
                if (undo && !vni && shape=='ư' && raw.Length==1 && Lower(raw[0])=='w') return raw;
                int t = Index(w[j])%6;
                w[j]=Case(w[j], Rows[Index(undo ? root : shape)+t]);
                if (shape=='ơ' && j>first && Root(w[j-1])=='u' && !(OpenUo(w,first) && j==w.Length-1))
                    w[j-1]=Case(w[j-1], Rows[Index(undo ? 'u' : 'ư')+Index(w[j-1])%6]);
                string shaped = Finish(w,-1);
                if (undo) return shaped+key;
                if (Plausible(shaped)) return shaped;
                // khoeo, ngoao: the last o is a vowel of its own, not a circumflex for the first.
                w = unshaped;
            }
        }
        if (!vni && k=='w' && end==0) return Word+Case(key,'ư');
        return Finish((new string(w)+key).ToCharArray(),-1);
    }
    public string Push(char key)
    {
        Type(key);
        if (leadVietnamese!=null && key!='\b' && !foreign && !deferred && Word!=raw && Plausible(Word,true)) {
            Lead = leadVietnamese;
            leadVietnamese = null;
        }
        return Word;
    }
    string Type(char key)
    {
        if (Word.Length>=32 && key!='\b') Reset();
        if (key=='\b') {
            repeatedKeys = null;
            if (Word.Length==0) { Reset(); return Word; }
            if ((!deferred && !foreign) || literal) return Compose(key);
            string shorter = Word.Substring(0,Word.Length-1), lead = Lead, revised = leadVietnamese, before = last;
            Context previous = context;
            Reset();
            context = previous;
            last = before;
            foreach (char c in shorter) Type(c);
            Lead = lead;
            leadVietnamese = revised;
            // Backspace is delivered natively and removes one visible letter. After a slip such as
            // "tieengsl" the marks come back with the next key, never while still deleting.
            if (Word!=shorter) {
                pendingVietnamese = Word;
                repeatedKeys = null;
                Word = raw = shorter;
                foreign = literal = false;
                deferred = true;
            }
            return Word;
        }
        if (vni && deferred) {
            string keys = raw;
            Word = raw = "";
            pendingVietnamese = null;
            deferred = false;
            foreach (char c in keys) Compose(c);
        }
        if (vni || foreign) return Compose(key);
        if (repeatedKeys!=null) {
            // Repeated tone keys undo a mark at word end, but both letters belong in a longer word.
            foreign = true;
            Word = raw = repeatedKeys + key;
            repeatedKeys = null;
            return Word;
        }
        // Composed letters in raw mean Backspace cut a Vietnamese word: no keys are left to restore as English.
        if (literal || Array.Exists(raw.ToCharArray(), c => c>127)) return Compose(key);
        string candidate = raw + key;
        // "this" stays English, so a second s asks for the Vietnamese reading.
        if (deferred && raw.Equals("this",StringComparison.OrdinalIgnoreCase) && Lower(key)=='s') {
            string keys = raw;
            Word = raw = "";
            deferred = false;
            foreach (char c in keys) Compose(c);
            return Word;
        }
        if (Loanwords.Contains(candidate) || (candidate.Equals("bus",StringComparison.OrdinalIgnoreCase) &&
            string.Equals(last,"xe",StringComparison.OrdinalIgnoreCase))) {
            deferred = true;
            pendingVietnamese = null;
            return Word = raw = candidate;
        }
        bool known = English.Contains(candidate);
        bool prefix = Prefixes.Contains(candidate);
        bool shortTone = ShortTone(candidate);
        bool english = known && (context==Context.English ||
            (Standalone.Contains(candidate) &&
                !(context==Context.Vietnamese && candidate.Equals("this",StringComparison.OrdinalIgnoreCase))) ||
            (context==Context.Neutral && !shortTone && !VietnameseFirst.Contains(candidate)));
        bool hold = prefix && (context==Context.English || !shortTone || candidate.Length>=3 ||
            (!known && Lower(candidate[0])!='a'));
        if (context==Context.Vietnamese && !known && candidate.Length>=3 && !deferred)
            hold = false;
        if (known && !english) hold = false;
        if (context!=Context.Vietnamese && raw.Length>1 &&
            "aeo".IndexOf(Lower(key))>=0 && Lower(raw[raw.Length-1])==Lower(key))
            hold |= Array.IndexOf(Initials,raw.Substring(0,raw.Length-1).ToLowerInvariant())>=0;
        hold |= deferred && raw.IndexOf("x",StringComparison.OrdinalIgnoreCase)>0;
        if (ShownAtOnce.Contains(candidate)) hold = false;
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
        // "mongoo" undoes a circumflex set from a distance, so it may still become "mongoose".
        bool distant = raw.Length>0 && candidate.Length>2 && "aeo".IndexOf(Lower(key))>=0 &&
            Lower(candidate[candidate.Length-2])==Lower(key) && Lower(candidate[candidate.Length-3])!=Lower(key);
        if ((repeat || distant) && resync && raw!=candidate) repeatedKeys = candidate;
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
        if (foreign && retone!=null) {
            if (key!='\b' && (vni ? "12345" : "sfrxj").IndexOf(Lower(key))>=0) {
                Word = retone;
                foreign = false;
            }
            retone = null;
        }
        if (literal && !vni && Lower(key)=='w' && Lower(Word[0])=='w' && Word.Length==1) {
            foreign = true;
            return Word = raw = Word+key+key;
        }
        if (foreign) {
            Word = key=='\b' ? Word.Substring(0,Word.Length-1) : Word+key;
            if (Word.Length==0) Reset();
            return Word;
        }
        resync = false;
        bool repeated = raw.Length>0 && Lower(raw[raw.Length-1])==Lower(key);
        Word = Transform(key);
        // Only a doubled key is an undo. "beeper" also toggles ê, but must keep every letter.
        if (key!='\b' && resync && repeated) literal = true;
        // After Backspace raw holds composed text, so follow Word once a tone moves: never restore "qúa".
        if (key=='\b' || (resync && repeated) ||
            (Array.Exists(raw.ToCharArray(), c => c>127) && !Word.StartsWith(raw,StringComparison.Ordinal))) raw = Word; else raw += key;
        if (Word.Length==0) literal = false;
        if (Word != raw && !Plausible(Word)) {
            // "tatf": wait for the corrected tone key instead of giving up on the syllable.
            if ((vni ? "12345" : "sfrxj").IndexOf(Lower(key))>=0) retone = Finish(Word.ToCharArray(),0);
            if (retone!=null && !Plausible(retone)) retone = null;
            Word = raw;
            foreign = true;
        }
        return Word;
    }
    static readonly string[] Initials = { "","b","c","ch","d","đ","g","gh","gi","h","k","kh","l","m","n","ng","ngh","nh","p","ph","q","qu","r","s","t","th","tr","v","x" };
    static readonly string[] Rimes = ("a ac ach ai am an ang anh ao ap at au ay ăc ăm ăn ăng ăp ăt âc âm ân âng âp ât âu ây " +
        "e ec em en eng eo ep et ê êch êm ên êng ênh êp êt êu i ia ich im in inh ip it iu iêc iêm iên iêng iêp iêt iêu " +
        "o oc oi om on ong op ot oa oac oach oai oam oan oang oanh oao oap oat oay oăc oăm oăn oăng oăp oăt " +
        "oe oem oen oeng oeo oet ooc oong ô ôc ôi ôm ôn ông ôp ôt ơ ơi ơm ơn ơp ơt " +
        "u ua uc ui um un ung up ut uâc uân uâng uât uây uê uêch uên uênh uơ uôc uôi uôm uôn uông uôt " +
        "uy uya uych uyn uynh uyp uyt uyu uyên uyêt ư ưa ưc ưi ưm ưn ưng ưp ưt ưu ươ ươc ươi ươm ươn ương ươp ươt ươu " +
        "y ych yn ynh yp yt yu ya yêm yên yêng yêt yêu").Split(' ');
    static readonly HashSet<string> Complete = new HashSet<string>(Rimes), Partial = MakePartial();
    // Every state on the way to a rime: a prefix with any of its marks still missing.
    static HashSet<string> MakePartial()
    {
        var partial = new HashSet<string>();
        foreach (string rime in Rimes)
            for (int n=1; n<=rime.Length; n++)
                for (int mask=0; mask<8; mask++) {
                    char[] part = rime.Substring(0,n).ToCharArray();
                    for (int j=0; j<n && j<3; j++) if ((mask>>j&1)!=0) part[j]=Root(part[j]);
                    partial.Add(new string(part));
                }
        // Not rimes, but typed on the way to ông and ôc when ow is corrected to oo.
        partial.Add("ơn"); partial.Add("ơng"); partial.Add("ơc");
        return partial;
    }
    // False when the word cannot be a Vietnamese syllable, so it is typed as English.
    static bool Plausible(string word, bool complete=false)
    {
        char[] w = word.ToCharArray();
        int end = w.Length;
        while (end > 0 && Index(w[end-1]) < 0) end--;
        if (end == 0) return !complete;
        int first = Start(w,end);
        string initial = word.Substring(0,first).ToLowerInvariant();
        if (Array.IndexOf(Initials,initial) < 0) return false;
        string fin = word.Substring(end).ToLowerInvariant();
        var vowels = new System.Text.StringBuilder();
        int tone = 0;
        for (int j = first; j < end; j++) { vowels.Append(Plain(w[j])); tone = Math.Max(tone,Index(w[j])%6); }
        string rime = vowels+fin;
        if (fin == "k") return rime == "ăk" || (rime == "ak" && tone == 0);
        if (!(complete ? Complete : Partial).Contains(rime)) return false;
        if (fin=="c" || fin=="ch" || fin=="p" || fin=="t")
            return tone==1 || tone==5 || (!complete && tone==0);
        return true;
    }
#if TEST
    public static IEnumerable<string> EnglishWords { get { return English; } }
    string prefix = "";
    public string Feed(char key)
    {
        string text=prefix+Lead+Word;
        if (key=='\b') {
            Push(key);
            text=text.Length>0 ? text.Substring(0,text.Length-1) : "";
        } else if (Accepts(key)) {
            if (Word.Length>=32) Reset();
            else text=text.Substring(0,text.Length-Lead.Length-Word.Length);
            Push(key);
            text+=Lead+Word;
        } else {
            text=text.Substring(0,text.Length-Lead.Length-Word.Length)+Boundary(key)+key;
        }
        prefix=text.Substring(0,text.Length-Lead.Length-Word.Length);
        return text;
    }
#endif
}
