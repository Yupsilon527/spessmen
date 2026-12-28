using UnityEngine;
using UnityEngine.UI;

public class PartTooltip : PartCompBase
{
    private void Start()
    {
        Clear();
    }
    public void ShowPart(PurchaseData part)
    {
        ShowPart(part.scriptable,true);

        if (part.scriptable.attach != ItemDefines.PartCondition.Anywhere)
            description.text += "<br>" + LanguageController.main.Translate("UI Table", "condition_" + part.scriptable.attach);
    }
    public void ShowPartData(DataItemPart part, bool justPurchase, bool includeAttach)
    {
        ShowPart(part.scriptable,false,true);

        if (includeAttach && part.scriptable.attach != ItemDefines.PartCondition.Anywhere)
            description.text += "<br>" + LanguageController.main.Translate("UI Table", "condition_" + part.scriptable.attach);

        float grantedSpeed = part.GetSpeedGranted(TourneyController.main.GetPlayerRacer());
        if (grantedSpeed > 0)
        {
            string speedLabel = LanguageController.main.Translate("UI Table", "GrantedSpeed").Replace("%value%", grantedSpeed.ToString("F1"));
            description.text += "<br>" + speedLabel;
        }
        float grantedGas = part.GetFuelGranted(TourneyController.main.GetPlayerRacer());
        if (grantedGas > 0)
        {
            string fuelLabel = LanguageController.main.Translate("UI Table", "GrantedFuel").Replace("%value%", grantedGas.ToString("F1"));
            description.text += "<br>" + fuelLabel;
        }

        if (value != null)
        {
            value.text = EconomyDefines.FormatGold( Mathf.Ceil(part.scriptable.GetBasePrice() * (justPurchase ? 1 : EconomyDefines.partResellPrice)), EconomyDefines.PriceType.sell);
        }
        if (toggleActive)
            gameObject.SetActive(true);
        if (description != null)
            LayoutRebuilder.MarkLayoutForRebuild(description.transform as RectTransform);

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
    }
}
