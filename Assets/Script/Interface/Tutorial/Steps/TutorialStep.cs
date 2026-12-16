using UnityEngine;

public abstract class TutorialStep : MonoBehaviour
{
    public abstract bool Executed(TutorialController context);
    public virtual void Setup(TutorialController context) { }
    public virtual void Cleanup(TutorialController context) { context.StopAllCoroutines(); }
}

public abstract class BlockerStep : TutorialStep
{
    public bool blocked = false;
    public float borders = 0;
    public RectTransform blockedRect;
    public override void Setup(TutorialController context)
    {
        if (blocked)
        {
            var copyTo = context.blocker.GetComponent<RectTransform>();
            var copyFrom = blockedRect;

            copyTo.anchorMin = copyFrom.anchorMin;
            copyTo.anchorMax = copyFrom.anchorMax;
            copyTo.anchoredPosition = copyFrom.anchoredPosition;
            copyTo.sizeDelta = copyFrom.sizeDelta  + Vector2.one * borders;

            context.blocker.gameObject.SetActive(true);
        }
        base.Setup(context);
    }
    public override void Cleanup(TutorialController context)
    {
        base.Cleanup(context);
        context.blocker.gameObject.SetActive(false);
    }
}
