using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class RacerToonTable
{
    public Racer racer;
    public Toon toon;
    public GameObject character;
    public float displaySpeed;
    public SpecialEffectController boostEffects;
    public void Alert(string label, Color color, string atp)
    {
        toon.Alert(label, color, atp);
    }
    public void PlayAnimation(string animName, int priority = 0, float fadeTime = .1f, float delay = 0, bool forced = true)
    {
        toon.PlayAnimation(animName, priority, fadeTime, delay, forced);
    }
    public void AddAfterburnerEffects(SpecialEffectController specialEffect)
    {
        if (boostEffects != null)
            ClearAfterburnerEffects();
        boostEffects = specialEffect;
    }
    public void ClearAfterburnerEffects()
    {
        boostEffects.Stop();
    }
}


public class ArenaController : MonoBehaviour
{
    [Header("Components")]
    public Camera camera;
    public SpecialEffectPool epool;
    public ParallaxController parallax;
    public GameObject racerPrefab, opponentPrefab;
    public HashSet<RacerToonTable> racers = new();
    [Header("Toon Distance Delta")]
    public bool aroundTheBlock = false;
    [NonSerialized] public float dinstanceBlock, distanceHalf, viewportScale, distanceFactor;

    public float distanceDelta = 100;
    public float aheadDelta = .5f;
    [Header("Close Up")]
    public float closeDistance = .33f;
    [Header("Far Away")]
    public float distanceFarAwayDelta = 30;
    [Header("Start")]
    public float startDistance = 12;
    public float closeDelta = .5f;
    [Header("World Scroll")]
    public float a = 45;
    public float b = 1600;

    public static ArenaController main;
    private void Awake()
    {
        main = this;
        if (camera == null)
            camera = GetComponentInChildren<Camera>();
        if (epool == null)
            epool = GetComponentInChildren<SpecialEffectPool>();
        if (parallax == null)
            parallax = GetComponentInChildren<ParallaxController>();
    }
    private void OnEnable()
    {
        viewportScale = camera.orthographicSize * camera.aspect;

        foreach (var racer in racers)
        {
            racer.displaySpeed = racer.racer.stats.realSpeed;
            racer.toon.ResetAlertTimes();
            racer.toon.animator.SetBool("Driving", false);
        }
    }
    private void Update()
    {
        if (TourneyController.main.currentPhase > TourneyController.TourneyPhase.beforeRace)
        {
            UpdateRacerPositions();
            HandleFloatingText();
        }
    }
    public void OnNewRaceBegin()
    {
        dinstanceBlock = (TourneyController.main?.ongoingRace?.lapDistance ?? DifficultyDefines.lapDistanceBase);
        distanceHalf = dinstanceBlock * .5f;
        distanceFactor = 1 / distanceHalf;

        ResetAnimations();
        UpdateRacerPositions();
        HandleFloatingText();

        foreach (var racer in racers)
            racer.toon?.rivalLabel?.gameObject?.SetActive(racer.racer == TourneyController.main.GetPlayerRival());
    }
    public void UpdateRacerPositions()  //TODO
    {
        var playerRacer = GetPlayerToon();
        float approachDistance = distanceHalf * closeDistance;


        foreach (var racer in racers)
        {
            float distance = Mathf.Min(RaceDefines.maxDistance, racer.racer.position.distanceTraveled);
            float relativePosition = Mathf.Min(distance - playerRacer.racer.position.distanceTraveled, RaceDefines.maxSpeed);
            if (relativePosition == 0)
            {
                racer.toon.transform.position *= 0;
                continue;
            }

            float fA = relativePosition;
            if (aroundTheBlock)
            {
                fA %= dinstanceBlock;
                if (Mathf.Abs(fA) > distanceHalf)
                    fA = -dinstanceBlock * Mathf.Sign(relativePosition) + fA;
            }
            float fB = fA;

            if (Mathf.Abs(fB) > approachDistance)
            {
                fB = (approachDistance * distanceDelta + (Mathf.Abs(fB) - approachDistance) * distanceFarAwayDelta) * Mathf.Sign(fB);
            }
            else
            {
                fB *= distanceDelta;
            }
            if (fB > 0)
            {
                fB *= aheadDelta;
            }
            if (distance < startDistance)
            {
                float distanceMult = distance / startDistance;
                fB = fB * (closeDelta * distanceMult + 1 - distanceMult) * distanceFactor;
            }
            else
            {
                fB *= distanceFactor;
            }
            racer.toon.transform.position = Vector3.right * (fB * viewportScale);
        }

        float speed = Mathf.Min(RaceDefines.maxSpeed, playerRacer.racer.stats.realSpeed);
        float worldScroll = Mathf.Min(speed * a, b);
        if (playerRacer.racer.IsStunned()) worldScroll = 0;
        parallax?.SetWorldDelta(worldScroll);
    }
    void HandleFloatingText()
    {
        foreach (var racer in racers)
        {
            float realSpeed = Mathf.Min(RaceDefines.maxSpeed, racer.racer.stats.realSpeed);
            if (TourneyController.main.currentPhase > TourneyController.TourneyPhase.setup && !racer.toon.nextAlertTime.IsRunning() && realSpeed != racer.displaySpeed)
            {
                float delta = realSpeed - racer.displaySpeed;
                if (delta != 0)
                {
                    racer.Alert(delta.ToString("F1"), delta < 0 ? Color.red : Color.white, "center");
                    racer.displaySpeed = realSpeed;
                }
            }
            racer.toon.animator.SetBool("Driving", TourneyController.main.currentPhase >= TourneyController.TourneyPhase.racing && racer.displaySpeed > 0);

            bool boosting = TourneyController.main.currentPhase >= TourneyController.TourneyPhase.racing && racer.racer.modifiers.Filter(alignment: ModifierDefines.Flag.Boost).Length > 0;

            if (racer.toon.animator.GetBool("Boosting") && !boosting)
            {
                racer.ClearAfterburnerEffects();
            }
            racer.toon.animator.SetBool("Boosting", boosting);
        }
    }
    public void LoadRacers(Racer[] racers)
    {
        foreach (var racer in racers)
            LoadFighterPrefab(racer, racer.id == 0 ? racerPrefab : opponentPrefab, racer.playerShip);
    }
    public void Clear()
    {
        foreach (var racer in racers)
        {
            epool.DeactivateObject(racer.character);
            epool.DeactivateObject(racer.toon.gameObject);
        }
        racers.Clear();
        foreach (var ef in GetComponentsInChildren<SpecialEffectController>())
            ef.Stop();
    }

    public RacerToonTable LoadFighterPrefab(Racer racer, GameObject prefab, ShipScriptable character)
    {
        RacerToonTable gobject = new RacerToonTable()
        {
            racer = racer,
        };
        if (PoolToonForPlayer(prefab, transform) is Toon toon)
        {
            toon.character.toonType = CharacterResolver.ToonType.complete;
            toon.overlay.AssignRacer(racer);

            gobject.toon = toon;

            if (PoolPrefabForPlayer(character.prefab, toon.character.FindAttachPoint("origin")) is GameObject g)
            {
                toon.animator = g.GetComponentInChildren<Animator>();
                toon.character.Init();
                gobject.character = g;
            }
            toon.character.ChangeSortingOrder(-racer.id);
        }
        racers.Add(gobject);
        return gobject;
    }
    public Toon PoolToonForPlayer(GameObject prefab, Transform parent)
    {
        if (PoolPrefabForPlayer(prefab, parent) is GameObject gob)
        {
            var toon = gob.GetComponent<Toon>();

            // toon.character.ChangeLayer("Combatant");
            //  toon.character.ChangeSortingLayer("Players");
            toon.character.ChangeMaskInteraction(SpriteMaskInteraction.None);

            return toon;
        }
        return null;
    }
    public GameObject PoolPrefabForPlayer(GameObject prefab, Transform parent)
    {
        var gob = epool.PoolItem(prefab);
        if (gob != null)
        {

            gob.transform.SetParent(parent.transform);
            gob.transform.localPosition = Vector3.zero;
            gob.transform.localScale = prefab.transform.localScale;
            gob.transform.localRotation = Quaternion.identity;

            return gob;
        }
        return null;

    }
    public RacerToonTable GetPlayerToon()
    {
        return GetToonForRacer(TourneyController.main.GetPlayerRacer());
    }
    public RacerToonTable GetToonForRacer(Racer racer)
    {
        return racers.FirstOrDefault(t => t.racer == racer);
    }
    public void ResetAnimations()
    {
        foreach (var toon in racers)
        {
            toon.toon.ResetAnimation();
        }
    }
}
