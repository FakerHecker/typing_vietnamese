using System;

public static class Tones
{
    // Each row lists a syllable followed by its acute, grave, hook, tilde and dot forms.
    private static readonly string[] Tables = {
        "ba|bá|bà|bả|bã|bạ", "ca|cá|cà|cả|cã|cạ",
        "da|dá|dà|dả|dã|dạ", "ha|há|hà|hả|hã|hạ",
        "la|lá|là|lả|lã|lạ", "ma|má|mà|mả|mã|mạ",
        "na|ná|nà|nả|nã|nạ", "ta|tá|tà|tả|tã|tạ",
        "va|vá|và|vả|vã|vạ", "xa|xá|xà|xả|xã|xạ",
        "ban|bán|bàn|bản|bãn|bạn", "can|cán|càn|cản|cãn|cạn",
        "dan|dán|dàn|dản|dãn|dạn", "han|hán|hàn|hản|hãn|hạn",
        "lan|lán|làn|lản|lãn|lạn", "man|mán|màn|mản|mãn|mạn",
        "nan|nán|nàn|nản|nãn|nạn", "tan|tán|tàn|tản|tãn|tạn",
        "van|ván|vàn|vản|vãn|vạn", "an|án|àn|ản|ãn|ạn",
        "ai|ái|ài|ải|ãi|ại", "bao|báo|bào|bảo|bão|bạo",
        "cao|cáo|cào|cảo|cão|cạo", "dao|dáo|dào|dảo|dão|dạo",
        "hao|háo|hào|hảo|hão|hạo", "lao|láo|lào|lảo|lão|lạo",
        "mao|máo|mào|mảo|mão|mạo", "sao|sáo|sào|sảo|são|sạo",
        "tao|táo|tào|tảo|tão|tạo", "vao|váo|vào|vảo|vão|vạo",
        "bay|báy|bày|bảy|bãy|bạy", "cay|cáy|cày|cảy|cãy|cạy",
        "hay|háy|hày|hảy|hãy|hạy", "lay|láy|lày|lảy|lãy|lạy",
        "may|máy|mày|mảy|mãy|mạy", "nay|náy|này|nảy|nãy|nạy",
        "say|sáy|sày|sảy|sãy|sạy", "tay|táy|tày|tảy|tãy|tạy",
        "be|bé|bè|bẻ|bẽ|bẹ", "che|ché|chè|chẻ|chẽ|chẹ",
        "de|dé|dè|dẻ|dẽ|dẹ", "he|hé|hè|hẻ|hẽ|hẹ",
        "ke|ké|kè|kẻ|kẽ|kẹ", "le|lé|lè|lẻ|lẽ|lẹ",
        "me|mé|mè|mẻ|mẽ|mẹ", "ne|né|nè|nẻ|nẽ|nẹ",
        "re|ré|rè|rẻ|rẽ|rẹ", "se|sé|sè|sẻ|sẽ|sẹ",
        "te|té|tè|tẻ|tẽ|tẹ", "ve|vé|vè|vẻ|vẽ|vẹ",
        "bi|bí|bì|bỉ|bĩ|bị", "chi|chí|chì|chỉ|chĩ|chị",
        "di|dí|dì|dỉ|dĩ|dị", "hi|hí|hì|hỉ|hĩ|hị",
        "ki|kí|kì|kỉ|kĩ|kị", "li|lí|lì|lỉ|lĩ|lị",
        "mi|mí|mì|mỉ|mĩ|mị", "ni|ní|nì|nỉ|nĩ|nị",
        "si|sí|sì|sỉ|sĩ|sị", "ti|tí|tì|tỉ|tĩ|tị",
        "bo|bó|bò|bỏ|bõ|bọ", "cho|chó|chò|chỏ|chõ|chọ",
        "co|có|cò|cỏ|cõ|cọ", "do|dó|dò|dỏ|dõ|dọ",
        "ho|hó|hò|hỏ|hõ|họ", "lo|ló|lò|lỏ|lõ|lọ",
        "mo|mó|mò|mỏ|mõ|mọ", "no|nó|nò|nỏ|nõ|nọ",
        "ro|ró|rò|rỏ|rõ|rọ", "so|só|sò|sỏ|sõ|sọ",
        "to|tó|tò|tỏ|tõ|tọ", "vo|vó|vò|vỏ|võ|vọ",
        "bu|bú|bù|bủ|bũ|bụ", "cu|cú|cù|củ|cũ|cụ",
        "du|dú|dù|dủ|dũ|dụ", "hu|hú|hù|hủ|hũ|hụ",
        "lu|lú|lù|lủ|lũ|lụ", "mu|mú|mù|mủ|mũ|mụ",
        "nu|nú|nù|nủ|nũ|nụ", "su|sú|sù|sủ|sũ|sụ",
        "tu|tú|tù|tủ|tũ|tụ", "vu|vú|vù|vủ|vũ|vụ"
    };

    public static void Run(Action<bool, string, string> check)
    {
        if (check == null) throw new ArgumentNullException("check");
        const string telex = "sfrxj";
        const string vni = "12345";
        const string delayed =
            " bas cas car har las mas tas var ans bes des lef les mes mer nex res ses ser tes tex ver " +
            "dis dif kis lis mis mir sis bos chos cos cof cor hos los mos mor sof sor bus bur cur mus ";
        foreach (string row in Tables)
        {
            string[] forms = row.Split('|');
            for (int i = 0; i < 5; i++)
            {
                string keys = forms[0] + telex[i];
                bool pending = delayed.Contains(" "+keys+" ");
                string boundary = pending ? " " : "";
                if (pending) check(false, keys, keys);
                check(false, keys + boundary, forms[i + 1] + boundary);
                check(true, forms[0] + vni[i], forms[i + 1]);
                check(false, forms[0].ToUpperInvariant() + telex[i] + boundary, forms[i + 1].ToUpperInvariant() + boundary);
                check(true, forms[0].ToUpperInvariant() + vni[i], forms[i + 1].ToUpperInvariant());
            }
        }
        check(false, "hoaf", "hòa");
        check(true, "hoa2", "hòa");
        check(false, "thuys", "thúy");
        check(true, "thuy1", "thúy");
        check(false, "Hoaf thuys", "Hòa thúy");
        check(true, "Hoa2 thuy1", "Hòa thúy");
        check(false, "HOAF THUYS", "HÒA THÚY");
        check(true, "HOA2 THUY1", "HÒA THÚY");
    }
}
