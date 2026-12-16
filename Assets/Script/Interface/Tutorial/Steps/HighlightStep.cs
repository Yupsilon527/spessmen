
using UnityEngine;

public abstract class HighlightStep : BlockerStep
{
    public string message;
    public RectTransform messageRect;
    public override void Setup(TutorialController context)
    {
        base.Setup(context);

        context.messageBox?.gameObject?.SetActive(true);
        context.messageBox?.Show(message);

        if (messageRect!= null)
        {
            var copyTo = context.messageBox.GetComponent<RectTransform>();
            var copyFrom = messageRect;

            copyTo.anchorMin = copyFrom.anchorMin;
            copyTo.anchorMax = copyFrom.anchorMax;
            copyTo.anchoredPosition = copyFrom.anchoredPosition;
            copyTo.sizeDelta = copyFrom.sizeDelta;

        }

    }
    public override void Cleanup(TutorialController context)
    {
        context.messageBox?.gameObject?.SetActive(false);
        base.Cleanup(context);
    }
}
