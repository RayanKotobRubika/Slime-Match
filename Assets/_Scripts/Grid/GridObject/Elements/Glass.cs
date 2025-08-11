using UnityEngine;

public class Glass : GridObject
{
    public int Solidity = 1;
    public Shape InnerShape;

    public void BreakGlass()
    {
        Solidity--;
    }
}