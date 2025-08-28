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
        UpdateVisual();
    }

    public void HitGlass()
    {
        Solidity--;
        PlayVFX();
        UpdateVisual();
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

    private void UpdateVisual()
    {
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        Material gel = renderer.materials[0];
        Material outline = renderer.materials[1];
        
        switch (Solidity)
        {
            case 4:
                gel.SetFloat("_dissolve", -1);
                outline.SetFloat("_dissolve", -1);
                break;
            case 3:
                gel.SetFloat("_dissolve", -1);
                outline.SetFloat("_dissolve", -0.33f);
                break;
            case 2:
                gel.SetFloat("_dissolve", -1);
                outline.SetFloat("_dissolve", 1);
                break;
            case 1:
                gel.SetFloat("_dissolve", -0.33f);
                outline.SetFloat("_dissolve", 1);
                break;
        }
    }
}