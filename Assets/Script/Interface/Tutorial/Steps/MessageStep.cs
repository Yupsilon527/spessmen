using UnityEngine;

public class MessageStep : BlockerStep
{
    public bool refit = false;
    public string message;
    public override bool Executed(TutorialController context)
    {
        return context?.inputBox?.continuePressed ?? true;
    }

    public override void Setup(TutorialController context)
    {
        base.Setup(context);

        context.inputBox?.gameObject?.SetActive(true);
        context.inputBox?.Show(message);

        if (refit)
        {
            var copyTo = context.inputBox.GetComponent<RectTransform>();
            var copyFrom = blockedRect;

            copyTo.anchorMin = copyFrom.anchorMin;
            copyTo.anchorMax = copyFrom.anchorMax;
            copyTo.anchoredPosition = copyFrom.anchoredPosition;
            copyTo.sizeDelta = copyFrom.sizeDelta;

        }
    }
    public override void Cleanup(TutorialController context)
    {
        context.inputBox?.gameObject?.SetActive(false);
        base.Cleanup(context);
    }
}
