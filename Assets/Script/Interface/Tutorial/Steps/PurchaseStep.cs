using System.Linq;

public class PurchaseStep : HighlightStep
{
    public override bool Executed(TutorialController context)
    {
        return DataItemPlayer.main.shop.itemActions.Any( i=> i.wasPurchased) || DataItemPlayer.main.econ.gold.GetValue()<= DataItemPlayer.main.shop.GetResetCost();
    }
}
