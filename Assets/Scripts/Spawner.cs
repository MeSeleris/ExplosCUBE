using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Handler _handler;
    [SerializeField] private Cube _prefabToSpawn;
    [SerializeField] private Transform _transform;
    private List<Rigidbody> _cubes = new List<Rigidbody>();

    private int _spawnMin = 2;
    private int _spawnMax = 6;
    private float _scaleDivide = 2f;

    private void OnEnable()
    {
        _handler.Destroing += Destroyer;
    }

    private void OnDisable()
    {
        _handler.Destroing -= Destroyer;
    }

    private void Start()
    {
        Cube spawnedCube = Instantiate(_prefabToSpawn, _transform.position, transform.rotation);
    }

    public List<Rigidbody> Spawn(Cube cube)
    {
        
        int _currentSpawn = Random.Range(_spawnMin, _spawnMax + 1);
        int parentCurrentChance = cube.CurrentChance;

        for (int i = 0; i < _currentSpawn; i++)
        {
            Vector3 spawnPosition = cube.transform.position;
            Quaternion spawnRotation = Quaternion.identity;

            Cube spawnedCube = Instantiate(_prefabToSpawn, spawnPosition, spawnRotation);
            spawnedCube.SetChildChance(parentCurrentChance);

            Vector3 newScale = cube.transform.localScale / _scaleDivide;
            spawnedCube.transform.localScale = newScale;

            spawnedCube.enabled = true;

            _cubes.Add(spawnedCube.Rigidbody);
        }

        return _cubes;
    }

    private void Destroyer(Cube cube)
    {
        Destroy(cube.gameObject);
    }
}
