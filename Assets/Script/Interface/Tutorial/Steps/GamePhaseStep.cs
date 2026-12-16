
public class GamePhaseStep : HighlightStep
{
    public TourneyController.TourneyPhase comparephase;
    public override bool Executed(TutorialController context)
    {
        return TourneyController.main.currentPhase == comparephase;
    }
}
