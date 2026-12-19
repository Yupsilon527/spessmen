

using UnityEngine;

[CreateAssetMenu(fileName = "Effect Bundle", menuName = "Abilities/Effects/Visual/Effect Bundle")]
public class EffectTable : VisualEffectSO
{
    public BaseEffectSo[] bundle;
    public override bool AffectRacer(Racer c, Racer t, Ability s, float m, int r)
    {
        foreach (var ef in bundle)
        {
            ef.AffectRacer(c, t, s, m, r) ;
        }
        return false;
    }
}