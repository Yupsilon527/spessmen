
using System.Linq;
using UnityEngine;

public class Racer
{
    public int id = 0;
    public float distanceRaced;

    public ShipScriptable playerShip;
    public RacerComponent[] components;
    public RacerStatsTable stats;
    public RacerPosition position;
    public RacerAbilities abilities;
    public RacerModifiers modifiers;
    public Racer(int rId)
    {
        id = rId;
        if (id == 0)
            playerShip = DataItemPlayer.main.car.scriptable;
        else if (id == 1 && DataItemPlayer.main.car.rival != null)
            playerShip = DataItemPlayer.main.car.rival.scriptable;
        else
        {

            var validRacers = ResourceCache.main.ships.Where(ship => !TourneyController.main.leaderboard.Keys.Any(racer => racer.playerShip == ship)).ToArray();
            if (validRacers.Length > 0)
                playerShip = validRacers[Mathf.RoundToInt((validRacers.Length - 1) * Random.value)];
            else
                playerShip = ResourceCache.main.ships[Mathf.RoundToInt((ResourceCache.main.ships.Count - 1) * Random.value)];
        }

        stats = new(this);
        position = new(this);
        abilities = new(this);
        modifiers = new(this);
        components = new RacerComponent[]
        {
            abilities,modifiers,stats,position
        };
    }

    public Racer GetRival()
    {
        if (id == 0)
            return TourneyController.main.GetPlayerRival();
        else
            return TourneyController.main.GetPlayerRacer();
    }
    public virtual void HandleRacePhase(RaceDefines.RacePhase phase)
    {
        foreach (var component in components)
        {
            component.HandleRacePhase(phase);
        }
        switch (phase)
        {
            case RaceDefines.RacePhase.RaceBegin:
                ListenToEvent(ShipDefines.PartEvent.OnRaceStart);
                break;
            case RaceDefines.RacePhase.RaceTick:
                ListenToEvent(ShipDefines.PartEvent.OnTimePass);
                break;
            case RaceDefines.RacePhase.RaceEnd:
                ListenToEvent(ShipDefines.PartEvent.OnRaceFinish);
                break;
        }
    }
    public void ListenToEvent(ShipDefines.PartEvent evt)
    {
        abilities.ListenToEvent(evt);
        modifiers.ListenToEvent(evt);
        if (evt == ShipDefines.PartEvent.OnLucky)
            ArenaController.main.GetToonForRacer(this).Alert(LanguageController.main.Translate("UI Table", "Lucky"), Color.green, "center");
    }
    #region States and Properties
    public virtual bool GetState(ModifierDefines.State State)
    {
        return (modifiers != null && modifiers.GetState(State));
    }
    public virtual float GetPropertyAdditive(ModifierDefines.Property Property)
    {
        float value = 0;
        if (modifiers != null)
            value += modifiers.GetPropertyAdditive(Property);
        return value;
    }
    public virtual float GetPropertyMultiplicative(ModifierDefines.Property Property)
    {
        float value = 1;
        if (modifiers != null)
            value *= modifiers.GetPropertyMultiplicative(Property);
        if (value < 0)
            return 1 + value / (-value + .5f);
        return value;
    }
    #endregion
    #region Is
    public bool IsStunned()
    {
        return GetState(ModifierDefines.State.Stunned) && !GetState(ModifierDefines.State.StunImmune);
    }
    #endregion
    public override string ToString()
    {
        return "Racer " + id;
    }
}
