using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Cube _prefabToSpawn;
    [SerializeField] private Transform _transform;
    private List<Rigidbody> cubes = new List<Rigidbody>();

    private int _spawnMin = 2;
    private int _spawnMax = 6;
    private int _spawnPosY = 5;

    private void Start()
    {
        Cube spawnedCube = Instantiate(_prefabToSpawn, _transform.position, transform.rotation);
    }

    public void Spawn(Cube cube)
    {
        int _currentSpawn = Random.Range(_spawnMin, _spawnMax + 1);
        int parentCurrentChance = cube.CurrentChance;

        for (int i = 0; i < _currentSpawn; i++)
        {
            Vector3 spawnPosition = cube.transform.position;
            Quaternion spawnRotation = Quaternion.identity;

            Cube spawnedCube = Instantiate(_prefabToSpawn, spawnPosition, spawnRotation);
            spawnedCube.SetChildChance(parentCurrentChance);

            Vector3 newScale = DivideScale(cube);
            spawnedCube.transform.localScale = newScale;

            spawnedCube.enabled = true;

            cubes.Add(spawnedCube.Rigidbody);
        }
    }

    public List<Rigidbody> CopyList()
    {
        return cubes;
    }

    private Vector3 DivideScale(Cube cube)
    {
        float _scaleDivide = 2f;

        Vector3 scale = cube.transform.localScale / _scaleDivide;

        return scale;
    }
}
