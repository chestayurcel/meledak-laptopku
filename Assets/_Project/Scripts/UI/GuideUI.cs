using TMPro;
using UnityEngine;

namespace Aetherfall
{
    public sealed class GuideUI : MonoBehaviour
    {
        public const string MenuLabel = "Guide";
        public const string BackLabel = "Kembali";

        public TMP_Text reactions, towers, controls;
        public TMP_Text[] ratings;
        public UnityEngine.UI.Button close;

        private static string ColorName(ElementType element) =>
            $"<color=#{ColorUtility.ToHtmlStringRGB(element.GetColor())}>{element}</color>";

        public static string ReactionList(bool detailed)
        {
            string frost = ColorName(ElementType.Frost);
            string ember = ColorName(ElementType.Ember);
            string storm = ColorName(ElementType.Storm);
            if (!detailed)
                return $"{frost} + {ember}   Shatter\n{frost} + {storm}   Superconduct\n{ember} + {storm}   Overload";

            return $"{frost} + {ember}   <b>Thermal Shatter</b>\n" +
                   "Memberi kerusakan besar pada satu musuh.\n" +
                   $"{frost} + {storm}   <b>Superconduct</b>\n" +
                   "Petir merambat ke musuh terdekat.\n" +
                   $"{ember} + {storm}   <b>Overload</b>\n" +
                   "Ledakan melukai dan melumpuhkan musuh di sekitar.";
        }

        private static string RatingLabel(int stars)
        {
            // Ambil rentang HP dari aturan yang sama dengan layar hasil.
            int min = Nexus.MaxHealth, max = 0;
            for (int hp = 0; hp <= Nexus.MaxHealth; hp++)
            {
                if (GameManager.CalculateStars(hp) != stars) continue;
                min = Mathf.Min(min, hp);
                max = hp;
            }

            string range = min == max ? $"{min}" : $"{min}–{max}";
            string color = stars == 0 ? "FF939C" : "FFD082";
            string loss = stars == 0 ? " (kalah)" : "";
            return $"<color=#{color}><b>{stars} bintang</b></color>\n<size=88%>{range} HP{loss}</size>";
        }

        public void SetContent()
        {
            for (int i = 0; i < ratings.Length; i++)
                ratings[i].text = RatingLabel(3 - i);

            reactions.text = "Serang satu musuh dengan dua elemen berbeda\ndalam 4 detik. Urutan serangan bebas.\n" +
                             ReactionList(true) + "\nJeda reaksi tiap musuh adalah 1,2 detik.";
            towers.text = $"{ColorName(ElementType.Frost)} Spire<pos=200>Memperlambat musuh.\n" +
                          $"{ColorName(ElementType.Ember)} Mortar<pos=200>Membakar musuh di area serangan.\n" +
                          $"{ColorName(ElementType.Storm)} Obelisk<pos=200>Serangan kuat pada satu target.";
            controls.text = "Klik fondasi untuk membangun menara.\n" +
                            "Klik menara untuk menaikkan level atau menjualnya.\n" +
                            "<b>1 / 2 / 3</b>   Bangun Frost / Ember / Storm\n" +
                            "<b>Spasi</b>   Ubah kecepatan     <b>Esc</b>   Batal pilih atau jeda";
        }

        private void Awake()
        {
            SetContent();
            UIControls.Bind(close, BackLabel, Close);
        }

        public void Open() => gameObject.SetActive(true);
        public void Close() => gameObject.SetActive(false);
    }
}
