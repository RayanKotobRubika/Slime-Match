using System;
using UnityEngine;

public class TutorialGrid : GameGrid
{
    [Header("Tutorial")]
    [SerializeField] private TutorialSequence _tutorialSequence;
    [SerializeField] private TutorialTextScreen _tutorialTextScreen;
    [SerializeField] private MatchManager _matchManager;

    private TutorialSequenceType _previousSequenceType = TutorialSequenceType.None;

    protected override void Awake()
    {
    }

    protected override void Start()
    {
        base.Start();

        _matchManager.OnMatch += HandleMatch();
        
        ApplyCurrentSequenceElement();
    }

    private void OnDestroy()
    {
        _matchManager.OnMatch -= HandleMatch();
    }

    private Action HandleMatch()
    {
        return () =>
        {
            if (_tutorialSequence.CurrentSequenceElement.Type == TutorialSequenceType.Match)
            {
                ContinueSequence();
            }
        };
    }

    public void ContinueSequence()
    {
        _previousSequenceType = _tutorialSequence.CurrentSequenceElement.Type;
        _tutorialSequence.AdvanceSequence();
        
        ApplyCurrentSequenceElement();
    }

    private void ApplyCurrentSequenceElement()
    {
        switch (_tutorialSequence.CurrentSequenceElement.Type)
        {
            case TutorialSequenceType.Text:
                TextElement();
                break;
            case TutorialSequenceType.Match:
                MatchElement();
                break;
            case TutorialSequenceType.Grid:
                GridElement();
                break;
            case TutorialSequenceType.TextOverGrid:
                TextOverGridElement();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void TextElement()
    {
        if (_previousSequenceType == TutorialSequenceType.Text)
            _tutorialTextScreen.UpdateScreen(_tutorialSequence.CurrentSequenceElement);
        else
        {
            
            _tutorialTextScreen.DisplayScreen(_tutorialSequence.CurrentSequenceElement);
        }
    }

    private void MatchElement()
    {
        if (_previousSequenceType == TutorialSequenceType.Text)
            _tutorialTextScreen.HideScreen();
        
        // Display Arrow on matchable slimes
        
    }

    private void GridElement()
    {
        
    }

    private void TextOverGridElement()
    {
        
    }
}
