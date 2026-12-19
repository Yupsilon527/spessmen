public class PlayerEconomyController : PlayerComponent
{
    public Resource gold;
    public Resource freerolls;
    public override void Setup()
    {
        base.Setup();
        gold = new ResourceInt(0, "gold", false, false);
        freerolls = new ResourceInt(0, "rerolls", false, false);
    }

    public void GiveGold(float amount)
    {
        gold.GiveValue(amount);
        player.scope.ChangeVariable("player_gold_earned", Variables.Change.Case.add, amount);
        player.scope.ChangeVariable("player_gold_highest", Variables.Change.Case.max, amount);
    }
    public bool SpendGold(float amount)
    {
        if (CanAfford(amount))
        {
            gold.SubstractedValue(amount);
            player.scope.ChangeVariable("player_gold_spent", Variables.Change.Case.add, amount);
            return true;
        }
        return false;
    }
    public bool CanAfford(float amount)
    {
        return gold.GetValue() >= amount;
    }

}
