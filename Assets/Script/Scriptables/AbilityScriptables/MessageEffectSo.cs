using UnityEngine;

[CreateAssetMenu(fileName = "Message", menuName = "Abilities/Effects/Message")]
public class MessageEffectSo : BaseEffectSo
{
    public ShipDefines.PartEvent message;
    public override bool ActivateOnRacer(Racer c, Racer t, Ability s, float m, int r)
    {
        bool _ = base.ActivateOnRacer(c, t, s, m, r);
        if (_ && s != null)
        {
            t.ListenToEvent(message) ;
        }
        return _;
    }
    public override bool HasDescription()
    {
        return false;
    }

}
