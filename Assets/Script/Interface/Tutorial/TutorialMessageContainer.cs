using TMPro;

public class TutorialMessageContainer : ButtonBase
{
    public TextMeshProUGUI label;
    public bool continuePressed = true;
    public void Show(string text)
    {
        continuePressed = false;
        label.text = text;
    }

    public override void OnPressed()
    {
        continuePressed = true;
    }
}
