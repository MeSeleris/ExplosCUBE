using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private float _explosionRadius;
    [SerializeField] private float _explosionForce;

    [SerializeField] private float _explosionRadiusVoidCube;
    [SerializeField] private float _explosionForceVoidCube;

    public void Explode(List<Rigidbody> cubes)
    {
        foreach (Rigidbody hit in cubes)
        {
            if (hit != null)
                hit.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
        }        
    }

    public void ExplodeVoidCube(Cube cube)     
    {
        float currentScale = cube.transform.localScale.x;

        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadiusVoidCube);

        foreach (Collider hit in colliders)
        {

            Rigidbody rigidbody = hit.GetComponent<Rigidbody>();

            if (rigidbody != null)
            {
                rigidbody.AddExplosionForce(_explosionForceVoidCube / currentScale, transform.position, _explosionRadiusVoidCube / currentScale);
            }
        }
                      
    }
}
