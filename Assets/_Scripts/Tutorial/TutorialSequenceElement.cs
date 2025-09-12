using System;
using UnityEngine;

[Serializable]
public struct TutorialSequenceElement
{
    public TutorialSequenceType Type;
    public string Text;
    public Vector2 Shape1;
    public Vector2 Shape2;
    public GameGridData GridData;
}