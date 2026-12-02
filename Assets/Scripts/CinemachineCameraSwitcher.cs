using System.Collections.Generic;
using Unity.Cinemachine; // Change to 'using Cinemachine;' if using Cinemachine 2.x
using UnityEngine;
using UnityEngine.InputSystem;

public class CinemachineCameraSwitcher : MonoBehaviour
{
    [SerializeField] private List<CinemachineVirtualCameraBase> cameras = new List<CinemachineVirtualCameraBase>();
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    private int currentIndex = 0;

    private void Start()
    {
        ApplyPriorities();
    }

    private void Update()
    {
        if (cameras.Count == 0) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentIndex = (currentIndex + 1) % cameras.Count;
            ApplyPriorities();
        }
    }

    private void ApplyPriorities()
    {
        for (int i = 0; i < cameras.Count; i++)
        {
            if (cameras[i] != null)
            {
                cameras[i].Priority = (i == currentIndex) ? activePriority : inactivePriority;
            }
        }
    }
}