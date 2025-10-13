using System;
using UnityEngine;

public class Handler : MonoBehaviour
{
    [SerializeField] private Raycaster _raycaster;
    [SerializeField] private Explosion _explosion;
    [SerializeField] private Spawner _spawner;

    public event Action<Cube> Destroing;

    private void OnEnable()
    {
        _raycaster.RayHiting += Control;
    }
    private void OnDisable()
    {
        _raycaster.RayHiting -= Control;
    }

    private void Control(Cube cube)
    {
        int examinationNum = UnityEngine.Random.Range(0 , cube.ChanceMax);

        if(examinationNum < cube.CurrentChance)
        {            
            _explosion.Explode(_spawner.Spawn(cube));
        }
        else
        {
            _explosion.ExplodeVoidCube(cube);
        }

        Destroing?.Invoke(cube);
    }
}
