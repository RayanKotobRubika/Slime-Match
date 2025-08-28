using System;
using UnityEngine;

public class Glass : GridObject
{
    public int Solidity = 1;
    public Shape InnerShape;

    [SerializeField] private float _shapeAnimationSlowFactor;
    [SerializeField] private ParticleSystem _glassBreakVFX;

    private void Start()
    {
        InnerShape.ChangeAnimationSpeed(_shapeAnimationSlowFactor);
    }

    public void HitGlass()
    {
        Solidity--;
        PlayVFX();
    }

    public Shape BreakGlass()
    {
        InnerShape.GridX = GridX;
        InnerShape.GridY = GridY;
        
        InnerShape.ChangeAnimationSpeed(1f);
        
        return InnerShape;
    }

    private void PlayVFX()
    {
        Vector3 dirToCam = Camera.main.transform.position - transform.position;
        Quaternion rotation = Quaternion.LookRotation(dirToCam);
        ParticleSystem ps = Instantiate(_glassBreakVFX, transform.position + Vector3.up, rotation);
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }
}