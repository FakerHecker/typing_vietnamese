using System;

// Each row is indexed by VNI tone number. Output is precomposed Unicode.
internal sealed class Engine
{
    const string Rows = "aáàảãạăắằẳẵặâấầẩẫậeéèẻẽẹêếềểễệiíìỉĩịoóòỏõọôốồổỗộơớờởỡợuúùủũụưứừửữựyýỳỷỹỵ";
    readonly bool vni;
    public Engine(bool vni) { this.vni = vni; Reset(); }
    public string Word { get; private set; }
    string raw = "";
    bool foreign, resync;
    public void Reset() { Word = ""; raw = ""; foreign = false; }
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
    static bool Plausible(string word)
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
        return !((fin == "c" || fin == "ch" || fin == "p" || fin == "t") && (tone == 2 || tone == 3 || tone == 4));
    }
#if TEST
    string prefix = "";
    public string Feed(char key)
    {
        if (key=='\b' && Word.Length==0) {
            if (prefix.Length>0) prefix=prefix.Substring(0,prefix.Length-1);
        } else if (char.IsLetter(key) || key=='\b' || (vni && char.IsDigit(key))) Push(key);
        else { prefix+=Word+key; Reset(); }
        return prefix+Word;
    }
#endif
}
