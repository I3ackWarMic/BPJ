using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IteraQuest
{
    public class LootTicker : MonoBehaviour
    {
        private static LootTicker _instance;
        private readonly Queue<string> _lines = new Queue<string>();
        private Text _text;

        public static void Bind(Text text)
        {
            if (_instance == null)
            {
                GameObject host = text.gameObject;
                _instance = host.GetComponent<LootTicker>() ?? host.AddComponent<LootTicker>();
            }
            _instance._text = text;
        }

        public static void Push(EquipmentItem item, int gold)
        {
            if (_instance == null) return;
            string goldLine = $"{Localization.T("loot.gold")} x{gold}";
            _instance._lines.Enqueue(goldLine);
            _instance._lines.Enqueue($"{item.itemName}  x1");
            while (_instance._lines.Count > 8) _instance._lines.Dequeue();
            _instance.Refresh();
        }

        private void Refresh()
        {
            if (_text == null) return;
            _text.text = string.Join("\n", _lines.ToArray());
        }
    }
}
