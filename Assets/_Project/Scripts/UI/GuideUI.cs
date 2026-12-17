using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aetherfall
{
    public sealed class GuideUI : MonoBehaviour
    {
        public TMP_Text reactions, towers, controls;
        public Button close;

        private static string ColorName(ElementType element) =>
            $"<color=#{ColorUtility.ToHtmlStringRGB(element.GetColor())}>{element}</color>";

        public static string ReactionList(bool detailed)
        {
            string frost = ColorName(ElementType.Frost);
            string ember = ColorName(ElementType.Ember);
            string storm = ColorName(ElementType.Storm);
            string shatter = detailed ? "Thermal Shatter  ·  Burst damage" : "Shatter";
            string chain = detailed ? "Superconduct  ·  Chain lightning" : "Superconduct";
            string stun = detailed ? "Overload  ·  Area damage and stun" : "Overload";
            return $"{frost} + {ember}   {shatter}\n{frost} + {storm}   {chain}\n{ember} + {storm}   {stun}";
        }

        private void Awake()
        {
            reactions.text = "Hit an enemy with two different elements within 4s, in either order.\n" +
                             ReactionList(true) + "\nEach reaction has a 1.2s cooldown per enemy.";
            towers.text = $"{ColorName(ElementType.Frost)} Spire   Slows enemies\n" +
                          $"{ColorName(ElementType.Ember)} Mortar   Burns enemies in an area\n" +
                          $"{ColorName(ElementType.Storm)} Obelisk   Deals heavy damage to one target";
            controls.text = "Click a node to build, upgrade or sell.\n" +
                            "1 / 2 / 3   Build Frost / Ember / Storm\n" +
                            "Space   Switch speed     Esc   Close node or pause";
            UIControls.Bind(close, "Back", Close);
        }

        public void Open() => gameObject.SetActive(true);
        public void Close() => gameObject.SetActive(false);
    }
}
