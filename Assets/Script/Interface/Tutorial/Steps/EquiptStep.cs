using UnityEngine;

public class EquiptStep : HighlightStep
{
    public override bool Executed(TutorialController context)
    {
        if (ViewManager.Instance.shop.dragdrop.draggedToken != null)
        {
            context.messageBox?.Show(LanguageController.main.Translate("Tutorial","tutorial_partdesc_"+ ViewManager.Instance.shop.dragdrop.draggedToken.mPart.scriptable.partType));
        }
        else
        {
            context.messageBox?.Show(message);
        }
        return DataItemPlayer.main.car.stash.Count == 0;
    }
}
