using UnityEngine;

[CreateAssetMenu(fileName = "Player Resource", menuName = "Abilities/Effects/Player Resource")]
public class PlayerEffectSo : BaseEffectSo
{
    public enum PlayerEffectType
    {
        GiveGold,
        GiveRerolls,
    }
    public PlayerEffectType effectType;
    public float effectAmount;

    public override bool ActivateOnPlayer(DataItemPlayer player)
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
        return base.ActivateOnPlayer(player);
    }
}