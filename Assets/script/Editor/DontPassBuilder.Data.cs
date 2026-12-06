using UnityEditor;
using UnityEngine;

namespace DontPass.EditorTools
{
    /// <summary>Character roster, bags and the three-day progression.</summary>
    public static partial class DontPassBuilder
    {
        private static readonly string[] Questions =
        {
            "Siapa nama lengkapmu?",
            "Di mana alamatmu?",
            "Kapan kamu lahir?",
            "Apa tujuanmu ke karantina?",
        };

        private struct IdInfo
        {
            public string number, name, address, birth, sex, blood, eyes, valid;
        }

        private static readonly IdInfo LizzId = new IdInfo
        {
            number = "1284782916357139045817", name = "ELIZZABETH IMMERGREEN", address = "JKT, SOUTH, 1348",
            birth = "17/11/2047", sex = "FEMALE", blood = "O", eyes = "GREEN", valid = "17/11/2066"
        };
        private static readonly IdInfo KuroId = new IdInfo
        {
            number = "8930246728347690823049", name = "KURO KENT", address = "BGR, WEST, 7849",
            birth = "05/12/2045", sex = "MALE", blood = "O", eyes = "BROWN", valid = "06/07/2065"
        };
        private static readonly IdInfo AgnesId = new IdInfo
        {
            number = "1749028375834895234662", name = "AGNES AYON", address = "TAG, SOUTH, 6784",
            birth = "19/01/2040", sex = "FEMALE", blood = "AB", eyes = "RED", valid = "07/12/2065"
        };
        private static readonly IdInfo KiaraId = new IdInfo
        {
            number = "1698234508913465890234", name = "NAYA KIARA", address = "BDG, SOUTH, 3489",
            birth = "15/11/2047", sex = "FEMALE", blood = "O", eyes = "RED", valid = "15/11/2066"
        };
        // PLACEHOLDER card art (IdCard_Jurgen_PLACEHOLDER): no ID card was supplied for Jurgen.
        private static readonly IdInfo JurgenId = new IdInfo
        {
            number = "5520917348126604731", name = "JURGEN WALDEN", address = "SBY, EAST, 2210",
            birth = "02/03/2038", sex = "MALE", blood = "B", eyes = "BLACK", valid = "02/03/2066"
        };

        private static BagItem Item(string key, string label, bool suspicious = false) =>
            new BagItem { label = label, icon = S("BagItem_" + key), suspicious = suspicious };

        private static BagData Bag(string file, string label)
        {
            var r = L(file);
            var b = Asset<BagData>($"{DataDir}/Bags/{file}.asset");
            b.label = label;
            b.deskSprite = S(file);
            b.deskPosition = new Vector2(r.x + r.width / 2f, r.y + r.height / 2f);
            b.deskSize = new Vector2(r.width, r.height);
            EditorUtility.SetDirty(b);
            return b;
        }

        private static CharacterData Char(string asset, string displayName, bool anomaly, string portrait, string enraged,
            string idCard, IdInfo id, EyeState eyes, BagData bag, BagItem[] items, string greeting, string[] answers,
            float pitch, string tells)
        {
            var c = Asset<CharacterData>($"{DataDir}/Characters/{asset}.asset");
            c.displayName = displayName;
            c.isAnomaly = anomaly;
            c.portrait = S(portrait);
            c.enragedSprite = string.IsNullOrEmpty(enraged) ? null : S(enraged);
            c.idCardSprite = S(idCard);
            c.idNumber = id.number;
            c.fullName = id.name;
            c.address = id.address;
            c.birthDate = id.birth;
            c.country = "ENDONESIA";
            c.sex = id.sex;
            c.bloodType = id.blood;
            c.eyeColour = id.eyes;
            c.validUntil = id.valid;
            c.eyeState = eyes;
            c.bag = bag;
            c.bagItems = items;
            c.greeting = greeting;
            c.interrogation = new InterrogationLine[Questions.Length];
            for (int i = 0; i < Questions.Length; i++)
                c.interrogation[i] = new InterrogationLine { question = Questions[i], answer = answers[i] };
            c.voicePitch = pitch;
            c.tells = tells;
            EditorUtility.SetDirty(c);
            return c;
        }

        private static DayConfig Day(int number, string briefing, params CharacterData[] visitors)
        {
            var d = Asset<DayConfig>($"{DataDir}/Days/Day{number}.asset");
            d.dayNumber = number;
            d.briefing = briefing;
            d.characters = visitors;
            EditorUtility.SetDirty(d);
            return d;
        }

        private static DayConfig[] CreateData()
        {
            var tote = Bag("Bag_Tote", "Tas Jinjing");
            var small = Bag("Bag_Small", "Tas Kecil");
            var briefcase = Bag("Bag_Briefcase", "Koper Kulit");
            var duffel = Bag("Bag_Duffel", "Tas Duffel");
            var school = Bag("Bag_School", "Tas Sekolah");

            // ---------------- humans ----------------
            var kuro = Char("Human_Kuro", "Kuro Kent", false, "Char_Kuro_Human", null, "IdCard_Kuro", KuroId,
                EyeState.Normal, briefcase,
                new[] { Item("Laptop", "Laptop kantor, layarnya retak."), Item("Phone", "Ponsel. Tidak ada sinyal."), Item("Glasses", "Kacamata baca.") },
                "Malam. Aku sudah antre dua jam. Tolong cepat.",
                new[] { "Kuro Kent.", "BGR, sektor barat, blok 7849.", "Lima Desember 2045.", "Kantorku runtuh. Aku cuma butuh tempat aman untuk bekerja lagi." },
                0.85f, "Manusia. Semua data cocok.");

            var lizz = Char("Human_Lizz", "Lizz", false, "Char_Lizz_Human", null, "IdCard_Lizz", LizzId,
                EyeState.Normal, tote,
                new[] { Item("Cream", "Krim kulit dan salep herbal."), Item("Money", "Uang kertas dan beberapa koin."), Item("Headphones", "Headphone usang.") },
                "H-halo... apa aku boleh masuk?",
                new[] { "Elizzabeth Immergreen. Panggil saja Lizz.", "JKT, sektor selatan, 1348.", "Tujuh belas November 2047.", "Ibuku sudah di dalam karantina. Aku ingin bersamanya." },
                1.25f, "Manusia. Nama dieja 'Elizzabeth' (dua Z), sama dengan ID.");

            var agnes = Char("Human_Agnes", "Agnes", false, "Char_Agnes_Human", null, "IdCard_Agnes", AgnesId,
                EyeState.Normal, school,
                new[] { Item("Books", "Buku catatan medis."), Item("Pencil", "Pensil."), Item("Cream", "Salep luka.") },
                "Selamat malam, petugas! Aku bawa surat tugas dari klinik.",
                new[] { "Agnes Ayon.", "TAG, sektor selatan, 6784.", "Sembilan belas Januari 2040.", "Aku perawat. Mereka butuh tenaga medis di dalam." },
                1.1f, "Manusia. Mata merah memang tercatat di ID.");

            var kiara = Char("Human_Kiara", "Kiara", false, "Char_Kiara_Human", null, "IdCard_Kiara", KiaraId,
                EyeState.Normal, duffel,
                new[] { Item("Shirt", "Kemeja ganti."), Item("Camera", "Kamera dan tali leher."), Item("Cards", "Satu set kartu remi.") },
                "Yo. Jangan lama-lama, ya.",
                new[] { "Naya Kiara.", "BDG, sektor selatan, 3489.", "Lima belas November 2047.", "Aku fotografer. Aku mendokumentasikan pengungsian." },
                1.0f, "Manusia. Semua data cocok.");

            var jurgen = Char("Human_Jurgen", "Jurgen", false, "Char_Jurgen_Human", null, "IdCard_Jurgen_PLACEHOLDER", JurgenId,
                EyeState.Normal, small,
                new[] { Item("WateringCan", "Penyiram tanaman."), Item("Key", "Kunci gudang tua."), Item("Pot", "Rantang bekal.") },
                "Hmph. Malam.",
                new[] { "Jurgen Walden.", "SBY, sektor timur, 2210.", "Dua Maret 2038.", "Ladangku terbakar. Aku masih bisa menanam di dalam." },
                0.7f, "Manusia. Lengan baju hijau sama dengan foto ID.");

            // ---------------- anomalies ----------------
            var agnesA = Char("Anomaly_Agnes", "Agnes (anomali)", true, "Char_Agnes_Anomaly", "Char_Agnes_Enraged", "IdCard_Agnes", AgnesId,
                EyeState.Anomaly1, school,
                new[] { Item("Books", "Buku catatan medis."), Item("BloodBag", "Kantong darah. Setengah kosong.", true), Item("Pencil", "Pensil yang digigiti.") },
                "Sel-amat ma-lam, petugas!",
                new[] { "Agnes... Ayon. Agnes Ayon. Agnes Ayon.", "TAG, selatan, 6784. Ada banyak rumput di sana.", "Sembilan belas Januari... 2004.", "Aku lapar. Maksudku... aku perawat." },
                1.3f, "Telinga kuda (tidak ada di foto ID); mata merah tanpa pupil normal; kantong darah; tahun lahir 2004 (ID: 2040).");

            var kiaraA = Char("Anomaly_Kiara_A", "Kiara (anomali A)", true, "Char_Kiara_Anomaly_A", "Char_Kiara_Enraged", "IdCard_Kiara", KiaraId,
                EyeState.Normal, duffel,
                new[] { Item("Shirt", "Kemeja ganti."), Item("Hand", "Sebuah tangan manusia. Bukan miliknya.", true), Item("Camera", "Kamera. Lensanya berlumur sesuatu.") },
                "Yo. Jangan lama-lama, ya. Hehe.",
                new[] { "Naya Kiara.", "BDG, sektor utara, 3489.", "Lima belas November 2047.", "Memotret... orang-orang di dalam. Dari dekat." },
                1.05f, "Anting kuning (tidak ada di foto ID); tangan di tas; alamat UTARA (ID: SOUTH). Mata tampak normal: wajib cek alat lain.");

            var jurgenA = Char("Anomaly_Jurgen_A", "Jurgen (anomali A)", true, "Char_Jurgen_Anomaly_A", "Char_Jurgen_Enraged", "IdCard_Jurgen_PLACEHOLDER", JurgenId,
                EyeState.Anomaly2, small,
                new[] { Item("WateringCan", "Penyiram tanaman. Airnya merah."), Item("Foot", "Kaki manusia...", true), Item("Key", "Kunci gudang tua.") },
                "Hmph. Malam. Malam. Malam.",
                new[] { "Jurgen Walden.", "SBY, sektor timur, 2210.", "Dua Maret 2038.", "Menanam. Menanam sesuatu. Di dalam kalian." },
                0.65f, "Lengan baju merah (foto ID hijau); pupil tidak bereaksi; kaki di tas; jawaban tujuan janggal.");

            var lizzA = Char("Anomaly_Lizz", "Lizz (anomali)", true, "Char_Lizz_Anomaly", "Char_Lizz_Enraged", "IdCard_Lizz", LizzId,
                EyeState.Anomaly1, tote,
                new[] { Item("Cream", "Krim kulit."), Item("BloodyKnife", "Pisau dapur berlumur darah.", true), Item("Money", "Uang kertas basah.") },
                "Halo, petugas. Boleh aku masuk sekarang?",
                new[] { "Elizabeth Immergreen.", "JKT, sektor selatan, 1348.", "Tujuh belas November 2047.", "Ibuku... sudah di dalam. Aku harus menemuinya. Sekarang." },
                1.2f, "Rambut sedikit beda; mata merah; pisau berdarah; menyebut 'Elizabeth' (ID: 'Elizzabeth').");

            var jurgenB = Char("Anomaly_Jurgen_B", "Jurgen (anomali B)", true, "Char_Jurgen_Anomaly_B", "Char_Jurgen_Enraged", "IdCard_Jurgen_PLACEHOLDER", JurgenId,
                EyeState.Anomaly2, small,
                new[] { Item("Pot", "Rantang. Isinya bergerak."), Item("Key", "Kunci gudang tua."), Item("Glass", "Gelas kosong.") },
                "Malam, petugas. Cuaca bagus untuk bercocok tanam.",
                new[] { "Jurgen Walden.", "SBY, sektor timur, 2210.", "Dua Maret 2083.", "Ladangku terbakar. Aku masih bisa menanam di dalam." },
                0.75f, "Pensil di saku baju (tidak ada di foto ID); pupil tidak bereaksi; tahun lahir 2083 (ID: 2038).");

            var kiaraB = Char("Anomaly_Kiara_B", "Kiara (anomali B)", true, "Char_Kiara_Anomaly_B", "Char_Kiara_Enraged", "IdCard_Kiara", KiaraId,
                EyeState.Anomaly1, duffel,
                new[] { Item("Ball", "Bola sepak."), Item("Glasses", "Kacamata merah, lensanya pecah."), Item("Glass", "Gelas kaca.") },
                "...Yo.",
                new[] { "Naya... Kiara?", "BDG, sektor selatan, 3489.", "Lima belas November 2047.", "Kenapa kau terus menatap wajahku, petugas?" },
                0.95f, "Rambut beruban dan plester di wajah (tidak ada di ID); mata merah; ragu menyebut namanya.");

            return new[]
            {
                Day(1, "Shift pertama. Cocokkan wajah dengan foto ID dan gunakan semua alat di meja.",
                    kuro, agnesA, lizz, kiara),
                Day(2, "Laporan: anomali mulai meniru pendatang yang lolos kemarin. Periksa lebih teliti.",
                    jurgen, kiaraA, kuro, jurgenA, agnes),
                Day(3, "Malam terakhir sebelum gerbang disegel. Jangan biarkan satu pun lolos.",
                    lizzA, kiara, jurgenB, kuro, kiaraB, lizz),
            };
        }
    }
}
