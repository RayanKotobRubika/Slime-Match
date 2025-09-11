using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSequence : MonoBehaviour
{
    [SerializeField] private TutorialSequenceData _data;
    [SerializeField] public List<TutorialSequenceElement> Sequence { get; private set; }
    public TutorialSequenceElement CurrentSequenceElement { get; private set; }

    private void Awake()
    {
        Sequence = _data.Sequence;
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
        
    }
}

