using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "TutorialSequenceData", menuName = "VACSummerProject/TutorialSequenceData")]
public class TutorialSequenceData : ScriptableObject
{
    [SerializeField] public List<TutorialSequenceElement> Sequence { get; private set; }
}
