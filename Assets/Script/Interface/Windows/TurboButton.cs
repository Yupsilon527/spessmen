using UnityEngine;

public class TurboButton : ToggleButton
{
    public float turboSpeed = 2;

    public override void OnValueChanged()
    {
        base.OnValueChanged();
        Time.timeScale *= toggled ? turboSpeed : (1 / turboSpeed);
#if UNITY_EDITOR
        Time.timeScale *= toggled ? 10f : .1f;
#endif
    }
    private void OnDisable()
    {
        if (toggled)
        {
            SetToggled(false);
        }
    }
}
