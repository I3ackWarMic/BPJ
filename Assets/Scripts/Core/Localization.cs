using System.Collections.Generic;

namespace IteraQuest
{
    public static class Localization
    {
        private static readonly Dictionary<string, Dictionary<GameLanguage, string>> Table = new Dictionary<string, Dictionary<GameLanguage, string>>
        {
            ["game.title"] = Entry("IteraQuest", "อิเทราเควสต์", "循环征途", "이테라퀘스트", "IteraQuest", "イテラクエスト"),
            ["ui.select"] = Entry("Choose Hero", "เลือกตัวละคร", "选择角色", "영웅 선택", "Held wählen", "キャラ選択"),
            ["ui.male"] = Entry("Male", "ชาย", "男性", "남성", "Männlich", "男性"),
            ["ui.female"] = Entry("Female", "หญิง", "女性", "여성", "Weiblich", "女性"),
            ["class.warrior"] = Entry("Warrior", "นักดาบ", "剑士", "전사", "Krieger", "戦士"),
            ["class.mage"] = Entry("Mage", "นักเวทย์", "法师", "마법사", "Magier", "魔法使い"),
            ["class.monk"] = Entry("Monk", "นักบวชหมัด", "武僧", "무승", "Mönch", "モンク"),
            ["class.archer"] = Entry("Archer", "นักธนู", "弓手", "궁수", "Bogenschütze", "弓使い"),
            ["ui.start"] = Entry("Start Adventure", "เริ่มผจญภัย", "开始冒险", "모험 시작", "Abenteuer starten", "冒険を始める"),
            ["ui.challenge"] = Entry("Challenge Boss", "ท้าทายบอส", "挑战首领", "보스 도전", "Boss fordern", "ボスに挑む"),
            ["ui.auto.boss"] = Entry("Auto Challenge", "ท้าทายอัตโนมัติ", "自动挑战", "자동 도전", "Auto-Boss", "自動挑戦"),
            ["ui.retry"] = Entry("Fight Boss Again", "สู้บอสอีกครั้ง", "再次挑战", "다시 도전", "Erneut kämpfen", "再戦する"),
            ["ui.retreat"] = Entry("Retreat & Farm", "ถอยไปฟาร์ม", "撤退练级", "후퇴 후 파밍", "Zurück farmen", "撤退して育成"),
            ["ui.offline"] = Entry("Offline Rewards", "รางวัลออฟไลน์", "离线奖励", "오프라인 보상", "Offline-Belohnung", "オフライン報酬"),
            ["ui.prestige"] = Entry("Prestige Reset", "จุติรีเซ็ต", "转生重置", "환생", "Prestige", "転生"),
            ["ui.gold"] = Entry("Gold", "ทอง", "金币", "골드", "Gold", "ゴールド"),
            ["ui.dust"] = Entry("Upgrade Dust", "ผงตีบวก", "强化粉", "강화가루", "Staub", "強化粉"),
            ["ui.boss.skip"] = Entry("Skip Intro", "ข้ามฉากเปิดตัว", "跳过开场", "연출 건너뛰기", "Intro überspringen", "演出スキップ"),
            ["loot.gold"] = Entry("Gold pile", "กองเงิน", "金币堆", "골드더미", "Goldhaufen", "金貨の山"),
            ["alert.broken"] = Entry("Weapon broken", "อาวุธพัง", "武器损坏", "무기 파괴", "Waffe zerbrochen", "武器破損"),
            ["alert.damaged"] = Entry("Weapon dull", "อาวุธทื่อ", "武器磨损", "무기 마모", "Waffe stumpf", "武器摩耗")
        };

        private static Dictionary<GameLanguage, string> Entry(string en, string th, string cn, string kr, string de, string jp)
        {
            return new Dictionary<GameLanguage, string>
            {
                [GameLanguage.EN] = en,
                [GameLanguage.TH] = th,
                [GameLanguage.CN] = cn,
                [GameLanguage.KR] = kr,
                [GameLanguage.DE] = de,
                [GameLanguage.JP] = jp
            };
        }

        public static string T(string key)
        {
            GameLanguage language = GameSession.HasInstance ? GameSession.Instance.Language : GameLanguage.TH;
            if (Table.TryGetValue(key, out Dictionary<GameLanguage, string> row) && row.TryGetValue(language, out string value))
                return value;
            return key;
        }

        public static string ClassName(HeroClass heroClass)
        {
            switch (heroClass)
            {
                case HeroClass.Warrior: return T("class.warrior");
                case HeroClass.Mage: return T("class.mage");
                case HeroClass.Monk: return T("class.monk");
                default: return T("class.archer");
            }
        }
    }
}
