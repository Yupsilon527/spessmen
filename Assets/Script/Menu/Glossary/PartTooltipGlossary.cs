
public class PartTooltipGlossary : PartCompBase
{
    private void Start()
    {
        Clear();
    }
    public override void ShowPart(PartScriptable part, bool showCombos, bool skipRebuild = false)
    {
        base.ShowPart(part, showCombos);

        var boughtVariable = PlayerConfig.main.globalScope?.GetVariable("item_purchased_" + part.InternalName);
        var seenVariable = PlayerConfig.main.globalScope?.GetVariable("item_seen_" + part.InternalName);
        var winsVariable = PlayerConfig.main.globalScope?.GetVariable("items_races_won_with_" + part.InternalName);
        var seasonsVariable = PlayerConfig.main.globalScope?.GetVariable("items_seasons_won_with_" + part.InternalName);

        description.text += "<br><br>" + LanguageController.main.Translate("UI Table", "part_seen").Replace("%value%", seenVariable?.GetFloatValue().ToString("F0") ?? "0")
            +"<br>" + LanguageController.main.Translate("UI Table", "part_purchased").Replace("%value%", boughtVariable?.GetFloatValue().ToString("F0") ?? "0")
            +"<br>" + LanguageController.main.Translate("UI Table", "part_races_won_with").Replace("%value%", winsVariable?.GetFloatValue().ToString("F0") ?? "0")
            +"<br>" + LanguageController.main.Translate("UI Table", "part_seasons_won_with").Replace("%value%", seasonsVariable?.GetFloatValue().ToString("F0") ?? "0");
    }
}
