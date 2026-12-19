

using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RandomPartReplacer : Initializable
{
    public ItemDefines.PartType partType;
    public Image itemSprite;
    public float sizeDelta = 30;

    private void Start()
    {
        var allItems = ResourceCache.main.parts.Where(p => p.partType == partType && p.IsUnlocked()).ToList();
        if (allItems.Count > 0 )
        {
            var selection = allItems[Mathf.RoundToInt(Random.value * (allItems.Count - 1))];
            itemSprite.sprite = selection.icon;

            float size = Mathf.Max(selection.grid.width,selection.grid.height) * sizeDelta;
            GetComponent<RectTransform>().sizeDelta = Vector2.one * size;
        }
    }
}
