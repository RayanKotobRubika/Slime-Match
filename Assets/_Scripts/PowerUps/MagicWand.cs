using UnityEngine;

public class MagicWand : PowerUp
{
    [SerializeField] private MatchManager _matchManager;
    
    protected override void UseEffect()
    {
        _matchManager.MatchFirstFoundPair();
    }
}
