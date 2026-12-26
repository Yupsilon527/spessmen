using System.Collections.Generic;
using UnityEngine;

public class TutorialController : MonoBehaviour
{
    public TutorialBlocker blocker;
    public TutorialMessageContainer messageBox, inputBox;

    public List<TutorialStep> steps = new List<TutorialStep>();
    public int currentStep = 0;
    public Coroutine coroutine;
    public TutorialStep step => currentStep < steps.Count ? steps[currentStep] : null;
    public bool isRunning => coroutine != null;

    private void Start()
    {
        Cleanup();
        step?.Setup(this);
    }
    private void Update()
    {
        if (step?.Executed(this) ?? true)
        {
            NextStep();
        }
    }
    public void Progress()
    {
        NextStep();
    }
    public bool HasCompletedTutorial()
    {
        return currentStep < steps.Count;
    }
    void NextStep()
    {
        if (HasCompletedTutorial())
        {
            Cleanup();
            step?.Cleanup(this);
            currentStep++;
            if (HasCompletedTutorial())
            {
                step?.Setup(this);
            }
            else { 
                Hide(); }
        }
        else { Hide(); }
    }
    void Cleanup()
    {
        blocker.gameObject.SetActive(false);
        messageBox.gameObject.SetActive(false);
        inputBox.gameObject.SetActive(false);
    }
    void Hide()
    {
        gameObject.SetActive(false);
    }
}
