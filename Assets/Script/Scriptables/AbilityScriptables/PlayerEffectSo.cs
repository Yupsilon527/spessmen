using UnityEngine;

[CreateAssetMenu(fileName = "Player Effect", menuName = "Abilities/Effects/Player Effect")]
public class PlayerEffectSo : BaseEffectSo
{
    public enum PlayerEffectType
    {
        GiveGold,
        GiveRerolls,
    }
    public PlayerEffectType effectType;
    public float effectAmount;

    public override bool AffectPlayer(DataItemPlayer player)
    {
        switch (effectType)
        {
            case PlayerEffectType.GiveGold:
                player.econ.GiveGold(effectAmount);
                break;
            case PlayerEffectType.GiveRerolls:
                player.econ.freerolls.GiveValue(effectAmount);
                break;
        }
        return base.AffectPlayer(player);
    }
}