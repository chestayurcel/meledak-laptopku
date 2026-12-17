using UnityEngine;

namespace Aetherfall
{
    public enum ElementType { None, Frost, Ember, Storm }

    public static class ElementColors
    {
        public static Color GetColor(this ElementType element) => element switch
        {
            ElementType.Frost => new Color32(65, 174, 255, 255),
            ElementType.Ember => new Color32(255, 132, 40, 255),
            ElementType.Storm => new Color32(177, 111, 255, 255),
            _ => Color.white
        };
    }
}
