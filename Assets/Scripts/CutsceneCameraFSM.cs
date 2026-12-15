using Unity.Cinemachine;
using UnityEngine;

public class CutsceneCameraFSM : MonoBehaviour
{
    private enum CutsceneState { WorldPan, PlayerZoom, NpcZoom, Gameplay }

    [Header("Cinemachine Cameras")]
    [SerializeField] private CinemachineCamera worldPanCam;
    [SerializeField] private CinemachineCamera playerZoomCam;
    [SerializeField] private CinemachineCamera npcZoomCam;
    [SerializeField] private CinemachineCamera playerFollowCam;

    [Header("Cutscene Settings")]
    [SerializeField] private Transform worldCenter;
    [SerializeField] private MainPlayerController playerController;
    [SerializeField] private float panDuration = 4f;
    [SerializeField] private float playerZoomDuration = 3.5f;
    [SerializeField] private float npcZoomDuration = 3f;

    private CutsceneState currentState;
    private float stateTimer;

    private void Start()
    {
        if (playerController != null) playerController.enabled = false;
        EnterState(CutsceneState.WorldPan);
    }

    private void Update()
    {
        if (currentState == CutsceneState.Gameplay) return;

        stateTimer += Time.deltaTime;

        switch (currentState)
        {
            case CutsceneState.WorldPan:
                if (worldPanCam != null && worldCenter != null)
                {
                    worldPanCam.transform.RotateAround(worldCenter.position, Vector3.up, 35f * Time.deltaTime);
                    worldPanCam.transform.LookAt(worldCenter);
                }
                if (stateTimer >= panDuration) EnterState(CutsceneState.PlayerZoom);
                break;

            case CutsceneState.PlayerZoom:
                if (playerZoomCam != null)
                {
                    float t = Mathf.Clamp01(stateTimer / playerZoomDuration);
                    float zoomCurve = Mathf.Sin(t * Mathf.PI);
                    playerZoomCam.Lens.FieldOfView = Mathf.Lerp(60f, 28f, zoomCurve);
                }
                if (stateTimer >= playerZoomDuration) EnterState(CutsceneState.NpcZoom);
                break;

            case CutsceneState.NpcZoom:
                if (npcZoomCam != null)
                {
                    float tNpc = Mathf.Clamp01(stateTimer / npcZoomDuration);
                    npcZoomCam.Lens.FieldOfView = Mathf.Lerp(60f, 30f, tNpc);
                }
                if (stateTimer >= npcZoomDuration) EnterState(CutsceneState.Gameplay);
                break;
        }
    }

    private void EnterState(CutsceneState newState)
    {
        currentState = newState;
        stateTimer = 0f;

        if (worldPanCam != null) worldPanCam.Priority = (newState == CutsceneState.WorldPan) ? 20 : 10;
        if (playerZoomCam != null) playerZoomCam.Priority = (newState == CutsceneState.PlayerZoom) ? 20 : 10;
        if (npcZoomCam != null) npcZoomCam.Priority = (newState == CutsceneState.NpcZoom) ? 20 : 10;
        if (playerFollowCam != null) playerFollowCam.Priority = (newState == CutsceneState.Gameplay) ? 20 : 10;

        if (newState == CutsceneState.Gameplay && playerController != null)
        {
            playerController.enabled = true;
        }
    }
}
