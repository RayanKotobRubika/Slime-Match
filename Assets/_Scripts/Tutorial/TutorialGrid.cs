using System;
using UnityEngine;

public class TutorialGrid : GameGrid
{
    [Header("Tutorial")]
    [SerializeField] private TutorialSequence _tutorialSequence;
    [SerializeField] private GameObject _tutorialSequence2;
    
    protected override void Awake()
    { }

    private void ContinueSequence()
    {
        _tutorialSequence.AdvanceSequence();
        
        switch (_tutorialSequence.CurrentSequenceElement.Type)
        {
            case TutorialSequenceType.Text:
                // Text
                break;
            case TutorialSequenceType.Match:
                // Match
                break;
            case TutorialSequenceType.Both:
                // Both
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
