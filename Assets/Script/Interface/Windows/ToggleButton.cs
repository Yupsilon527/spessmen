using UnityEngine;

public class ToggleButton : ButtonBase
{
    protected bool toggled = false;
    public Color onColor = Color.white, offColor = Color.gray;
    public void SetToggled(bool value)
    {
        if (value == toggled) return;
        toggled = value;
        OnValueChanged();
    }
    public virtual void OnValueChanged()
    {
        if (buttonComponent?.targetGraphic != null)
            buttonComponent.targetGraphic.color = toggled ? onColor : offColor;
    }
    public override void OnPressed()
    {
        SetToggled(!toggled);
    }
}
