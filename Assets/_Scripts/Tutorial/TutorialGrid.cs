using System;
using UnityEngine;

public class TutorialGrid : GameGrid
{
    [Header("Tutorial")]
    [SerializeField] private TutorialSequence _tutorialSequence;

    private TutorialSequenceType _previousSequenceType = TutorialSequenceType.None;
    
    protected override void Awake()
    { }

    private void ContinueSequence()
    {
        _previousSequenceType = _tutorialSequence.CurrentSequenceElement.Type;
        _tutorialSequence.AdvanceSequence();
        
        switch (_tutorialSequence.CurrentSequenceElement.Type)
        {
            case TutorialSequenceType.Text:
                // Text
                break;
            case TutorialSequenceType.Match:
                // Match
                break;
            case TutorialSequenceType.Grid:
                // Grid
                break;
            case TutorialSequenceType.TextOverGrid:
                // Text Over Grid
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
