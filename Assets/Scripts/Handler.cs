using UnityEngine;

public class Handler : MonoBehaviour
{
    [SerializeField] private Raycaster _raycaster;
    [SerializeField] private Explosion _explosion;
    [SerializeField] private Spawner _spawner;

    private void OnEnable()
    {
        _raycaster.Ray += Control;
    }
    private void OnDisable()
    {
        _raycaster.Ray -= Control;
    }

    private void Control(Cube cube)
    {
        int examinationNum = Random.Range(0 , cube.ChanceMax);

        if(examinationNum < cube.CurrentChance)
        {
            _spawner.Spawn(cube);
            _explosion.Explode(_spawner.CopyList());
        }
        else
        {
            _explosion.ExplodeVoidCube(cube);
        }

        Destroy(cube.gameObject);
    }
}
