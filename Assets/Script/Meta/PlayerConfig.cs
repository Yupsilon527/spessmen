
using System;
using UnityEngine;
using Variables;

[Serializable]
public class PlayerConfig : Initializable
{
    public bool hasTutorial = false;
    public string saveKey = "variables";
    public ShipScriptable playerCharacter;
    public VariableScope globalScope;
    public static PlayerConfig main;
    SerialziedTourney ser;
    public bool tutorialEnabled => hasTutorial && playerCharacter.tutorialCharacter;
    protected override void Initialize()
    {
        if (main == null)
        {
            main = this;
            globalScope = new();
            LoadData();

            base.Initialize();
            GameObject.DontDestroyOnLoad(gameObject);
        }
        else
        {
            GameObject.Destroy(gameObject);
        }
    }
    #region Save
    private void OnApplicationQuit()
    {
        SaveData();
    }
    public void SaveData()
    {
        if (!initialized) return;
        Inspect("Saving " + name);

        SaveRun();
        SaveScope();

        PlayerPrefs.Save();
    }
    void SaveScope()
    {
        string globalScope = JsonUtility.ToJson(new VariableScopeSerializable(this.globalScope));
        Inspect($"Serialized playerScope {globalScope}");
        Inspect(globalScope);
        PlayerPrefs.SetString(saveKey + "-vars", globalScope);
    }
    void SaveRun()
    {
        if (TourneyController.main != null)
        {  
        ser = new SerialziedTourney(TourneyController.main);
            string tourneyString = JsonUtility.ToJson(ser);

            Inspect($"Serialized run {tourneyString}");
            Inspect(tourneyString);

            PlayerPrefs.SetString(saveKey+"-run", tourneyString);
            PlayerPrefs.SetInt(saveKey, 1);
        }
        else { 
        PlayerPrefs.SetInt(saveKey, 0);
    }
        Inspect("Global Scope:<br>"+globalScope.OutputDebugData());
    }
    public bool HasRun()
    {
        return PlayerPrefs.GetString(saveKey + "-run").Length > 0;
    }
    public void ClearRun()
    {
        PlayerPrefs.SetString(saveKey + "-run", "");
        PlayerPrefs.SetInt(saveKey, 0);
    }

    public bool LoadData()
    {
        Inspect("Loading data from save...");

        Inspect($"Deserialzie {saveKey}");
        if (PlayerPrefs.HasKey(saveKey))
        {
            LoadVars();
            return true;
        }

        return false;
    }
    SerialziedTourney LoadRun()
    {
        string serialized = PlayerPrefs.GetString(saveKey + "-run");
        Inspect("Deserialize data " + serialized);

        SerialziedTourney varData = JsonUtility.FromJson<SerialziedTourney>(serialized);
        if (varData != null)
        {
            return varData;
        }
        return null;
    }
    void LoadVars()
    {

        string serialized = PlayerPrefs.GetString(saveKey + "-vars");
        Inspect("Load run from data " + serialized);

        VariableScopeSerializable varData = JsonUtility.FromJson<VariableScopeSerializable>(serialized);
        if (varData != null)
        {
            varData.Deserialize(globalScope);
        }
    }
    public void EraseData()
    {
        PlayerPrefs.DeleteAll();
    }
    #endregion
    public void StartNewGame()
    {
        ViewManager.Instance.shop.dragdrop.Clear();
        ArenaController.main.Clear();
        TourneyController.main.Clear();
        DataItemPlayer.main.FromData(playerCharacter);
        TourneyController.main.FreshStart();
        ViewManager.Instance.OnNewGameBegin();
        if (tutorialEnabled)
            ViewManager.Instance.InitTutorial();
    }
    public void StartNewGameFromSaveData()
    {
        var run = LoadRun();
        run.player.Deserialize(DataItemPlayer.main);
        playerCharacter = DataItemPlayer.main.car.scriptable;
        run.Deserialize(TourneyController.main);
        ViewManager.Instance.ChangeView(ViewManager.Views.shopView);
    }
}
