using UnityEngine;
using System;

public class Inputer : MonoBehaviour
{
    private const int MouseButtonPress = 0;

    public event Action Click;

    private void Update()
    {
        if (Input.GetMouseButtonDown(MouseButtonPress))
        {
            Click?.Invoke();
        }
    }
}
