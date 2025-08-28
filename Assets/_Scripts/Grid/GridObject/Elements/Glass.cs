using System;
using UnityEngine;

public class Glass : GridObject
{
    public int Solidity = 1;
    public Shape InnerShape;

    [SerializeField] private float _shapeAnimationSlowFactor;
    [SerializeField] private ParticleSystem _glassBreakVFX;
    [SerializeField] private Vector3 _particleOffset;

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
        Quaternion rotation = Quaternion.LookRotation(Camera.main.transform.forward, Vector3.up);
        ParticleSystem ps = Instantiate(_glassBreakVFX, transform.position + _particleOffset, rotation);
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }
}