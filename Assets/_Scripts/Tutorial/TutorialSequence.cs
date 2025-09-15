using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSequence : MonoBehaviour
{
    [SerializeField] private TutorialSequenceData _data;
    public List<TutorialSequenceElement> Sequence { get; private set; } = new List<TutorialSequenceElement>();
    public TutorialSequenceElement CurrentSequenceElement { get; private set; }

    private void Awake()
    {
        foreach (TutorialSequenceElement sequenceElement in _data.Sequence)
        {
            Sequence.Add(sequenceElement);
        }
        CurrentSequenceElement = Sequence[0];
    }

    public void AdvanceSequence()
    {
        if (Sequence.Count <= 1)
        {
            EndTutorial();
            return;
        }
        
        Sequence.RemoveAt(0);
        CurrentSequenceElement = Sequence[0];
    }

    private void EndTutorial()
    {
        Debug.Log("Tutorial Ended");
    }
}

