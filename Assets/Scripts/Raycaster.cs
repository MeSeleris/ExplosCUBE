using System;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [SerializeField] private Inputer _inputer;

    private Ray _ray;
    private RaycastHit _hit;

    public event Action<Cube> Ray;

    private void OnEnable()
    {
        _inputer.Click += RayHit;
    }

    private void OnDisable()
    {
        _inputer.Click -= RayHit;
    }

    private void RayHit()
    {
        _ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(_ray, out _hit))
        {
            if (_hit.collider.TryGetComponent(out Cube cube))
            {
                Ray?.Invoke(cube);
            }

        }
    }
}
