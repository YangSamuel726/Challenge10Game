// 작성일: 26.12.21
// 책임: 카메라 시점 변경을 관리하는 스크립트

using Unity.Cinemachine;
using UnityEngine;

public class ViewManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _previewCamera;
    [SerializeField] private CinemachineCamera _playerCamera;
    [SerializeField] private CinemachineCamera _boardCamera;
    [SerializeField] private CinemachineCamera _doorCamera;

    private bool _canPlayerChangeView = false;
    private bool _isPlayerView = false;

    public bool CanPlayerChangeView => _canPlayerChangeView;
    public bool IsPlayerView => _isPlayerView;

    private void Update()
    {
        if (_canPlayerChangeView == true)
        {
            bool prevIsPlayerView = _isPlayerView;
            bool curIsPlayerView = InputModule.State.ChangeView;
            if (prevIsPlayerView != curIsPlayerView)
            {
                if (curIsPlayerView == true)
                {
                    SetViewToPlayer();
                }
                else
                {
                    SetViewToBoard();
                }
                _isPlayerView = curIsPlayerView;
            }
        }
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    [ContextMenu("OnlyPreview")]
    public void OnlyPreview()
    {
        _canPlayerChangeView = false;
        SetViewToPreview();
    }
    [ContextMenu("OnlyBoardView")]
    public void OnlyBoardView()
    {
        _canPlayerChangeView = false;
        SetViewToBoard();
    }

    [ContextMenu("PlayerBoardView")]
    public void PlayerBoardView()
    {
        _canPlayerChangeView = true;
        SetViewToBoard();
    }

    public void DoorView()
    {
        _canPlayerChangeView = false;
        SetViewToDoor();
    }

    private void SetViewToPreview()
    {
        _previewCamera.Prioritize();
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void SetViewToPlayer()
    {
        _playerCamera.Prioritize();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void SetViewToBoard()
    {
        _boardCamera.Prioritize();
        Cursor.lockState = CursorLockMode.None;
    }

    private void SetViewToDoor()
    {
        _doorCamera.Prioritize();
        Cursor.lockState = CursorLockMode.Locked;
    }
}
