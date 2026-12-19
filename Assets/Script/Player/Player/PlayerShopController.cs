using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerShopController : PlayerComponent
{
    public int numRerolls = 0;


    public List<PurchaseData> itemActions = new();
    public override void Setup()
    {
        itemActions = new();
    }
    public void ResetShop(bool hardReset)
    {
        if (hardReset)
        {
            numRerolls = 0;
        }
        else
        {
            if (player.econ.freerolls.GetValue() > 0)
            {
                player.econ.freerolls.SubstractedValue(1);
            }
            else { 
                numRerolls++;
            }
            player.TriggerEventOutOfRace(ShipDefines.PartEvent.ShopRerolled,false);
            player.score.GiveChaos(ItemDefines.chaosPerShopReset);
            player.scope.GetVariable("player_rerolls").Change(Variables.Change.Case.add, 1);
        }
        RegenerateShopItems(8);
        foreach (var item in itemActions)
        {
            var variable = PlayerConfig.main.globalScope.GetVariable("items_encountered_" + item.scriptable.InternalName) ;
            variable.SetFloatValue(variable.GetFloatValue() + 1);
        }
    }
    public void RegenerateShopItems(int total)
    {
        if (ResourceCache.main == null) return;

        List<PartScriptable> priorityParts = new();
        priorityParts.AddRange(player.car.parts.Select(p => p.scriptable));
        var playerPartsArray = priorityParts.ToArray();
        priorityParts.Clear();
        foreach (var part in playerPartsArray)
        {
            foreach (var c in part.combos)
            {
                priorityParts.Add(c.other);
            }
        }
        int level = TourneyController.main.GetCurrentRaceIndex();
        int fullslots = player.car.CountTilesTotal();
        float luckCoefficient = ItemDefines.LuckNumber(player?.GetPropertySpeculative(ModifierDefines.Property.luck_bonus) ?? 0);

        List<WeightPart> valid = new();
        foreach (var item in ResourceCache.main.parts.Where((PartScriptable item) => item.IsUnlocked()))
        {
            if (item.boonRarity >= ItemDefines.BoonRarity.rare && level == 0)
                continue;
            else if (item.boonRarity >= ItemDefines.BoonRarity.epic && level < RaceDefines.SeasonRaces)
                continue;
            if (item.partType == ItemDefines.PartType.expansion && fullslots == 100)
                continue;


            int rarityBonus = (int)item.boonRarity + 1;
            valid.Add(new WeightPart(item, priorityParts.Contains(item) ? (3 * rarityBonus * luckCoefficient) : (2 + rarityBonus * (luckCoefficient-1))));

        }

        PurchaseData.AccountLuck(valid);


        for (int i = 0; i < total; i++)
        {
            var newItem = new PurchaseData(valid);
            var seenCount = player.scope.GetVariable("item_seen_" + newItem.scriptable.InternalName);

            if (i < itemActions.Count)
            {
                if (!itemActions[i].playerLocked || itemActions[i].wasPurchased)
                {
                    seenCount.Change(Variables.Change.Case.add, 1);

                    itemActions[i] = newItem;
                }
            }
            else
            {
                seenCount.Change(Variables.Change.Case.add, 1);
                itemActions.Add(newItem);
            }
            player.score.GiveLuck(newItem.scriptable.boonRarity);
        }
    }
    public  float GetResetCost()
    {
        if (player.econ.freerolls.GetValue() > 0 || player.shop.numRerolls < player.GetPropertySpeculative(ModifierDefines.Property.shop_resets))
            return 0;
        return Mathf.Max(1, Mathf.Floor((1 + (TourneyController.main.GetCurrentRaceIndex())) * (player.shop.numRerolls + 1) * .6f));
    }
}
