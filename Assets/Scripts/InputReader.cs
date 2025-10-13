using UnityEngine;
using System;

public class InputReader : MonoBehaviour
{
    private const int CommandButtonIndex = 0;

    public event Action Clicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(CommandButtonIndex))
        {
            Clicked?.Invoke();
        }
    }
}
