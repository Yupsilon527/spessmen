
using UnityEngine;

[CreateAssetMenu(fileName = "Play TextEffect", menuName = "Abilities/Effects/Visual/Play TextEffect")]
public class PlayTextEffect : VisualEffectSO
{
    public string AlertName = "";

    public override bool ActivateOnRacer(Racer c, Racer t, Ability s, float m, int r)
    {
        bool _ = base.ActivateOnRacer(c, t, s, m, r);
        if (_ && s != null)
        {
            ArenaController.main.GetToonForRacer(t).Alert(AlertName, Color.white, AttachPoint);
        }
        return _;
    }
}
