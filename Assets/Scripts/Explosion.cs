using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private float _explosionRadius;
    [SerializeField] private float _explosionForce;

    public void Explode(List<Rigidbody> cubes)
    {
        foreach (Rigidbody hit in cubes)
        {
            if (hit != null)
                hit.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
        }        
    }
}
