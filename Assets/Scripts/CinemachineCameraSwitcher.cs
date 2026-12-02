using System.Collections.Generic;
using Unity.Cinemachine; // Change to 'using Cinemachine;' if using Cinemachine 2.x
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class CinemachineCameraSwitcher : MonoBehaviour
{
    [SerializeField] private List<CinemachineVirtualCameraBase> cameras = new List<CinemachineVirtualCameraBase>();
    [SerializeField] private string changeCamera = "ChangeCamera";

    private PlayerInput playerInput;
    private InputAction switchCamera;
    private int currentIndex = 0;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        if (playerInput == null || playerInput.actions == null) return;

        switchCamera = playerInput.actions.FindAction(changeCamera);
        if (switchCamera != null)
        {
            switchCamera.performed += OnSwitchCamera;
        }
    }

    private void OnDisable()
    {
        if (switchCamera != null)
        {
            switchCamera.performed -= OnSwitchCamera;
        }
    }

    private void Start()
    {
        ActivateCurrentCamera();
    }

    public void OnSwitchCamera(InputAction.CallbackContext context)
    {
        if (!context.performed || cameras.Count == 0) return;

        currentIndex = (currentIndex + 1) % cameras.Count;
        ActivateCurrentCamera();
    }

    private void ActivateCurrentCamera()
    {
        for (int i = 0; i < cameras.Count; i++)
        {
            if (cameras[i] != null)
            {
                cameras[i].gameObject.SetActive(i == currentIndex);
            }
        }
    }
}