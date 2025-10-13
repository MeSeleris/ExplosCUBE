using System;
using UnityEngine;

public class Raycaster : MonoBehaviour
{
    [SerializeField] private InputReader _inputer;

    private Ray _ray;
    private RaycastHit _hit;

    public event Action<Cube> RayHiting;

    private void OnEnable()
    {
        _inputer.Clicked += RayHit;
    }

    private void OnDisable()
    {
        _inputer.Clicked -= RayHit;
    }

    private void RayHit()
    {
        _ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(_ray, out _hit))
        {
            if (_hit.collider.TryGetComponent(out Cube cube))
            {
                RayHiting?.Invoke(cube);
            }

        }
    }
}
