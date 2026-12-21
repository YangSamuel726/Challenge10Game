// 작성일: 26.12.21
// 책임: 카메라 시점 변경을 관리하는 스크립트

using Unity.Cinemachine;
using UnityEngine;

public class ViewManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _playerCamera;
    [SerializeField] private CinemachineCamera _boardCamera;
    [SerializeField] private CinemachineCamera _doorCamera;

    private bool _canPlayerChangeView = true;
    private bool _changePlayerView = false;

    private void Update()
    {
        bool prevIsChangeView = _changePlayerView;
        bool isChangeView = InputModule.State.ChangeView;
        if (prevIsChangeView != isChangeView && _canPlayerChangeView == true)
        {
            if (isChangeView == true)
            {
                SetViewToPlayer();
            }
            else
            {
                SetViewToBoard();
            }
            _changePlayerView = isChangeView;
        }
    }

    [ContextMenu("SetViewToPlayer")]
    public void SetViewToPlayer()
    {
        _playerCamera.Prioritize();
        Cursor.lockState = CursorLockMode.Locked;
    }

    [ContextMenu("SetViewToBoard")]
    public void SetViewToBoard()
    {
        _boardCamera.Prioritize();
        Cursor.lockState = CursorLockMode.None;
    }

    [ContextMenu("SetViewToDoor")]
    public void setViewToDoor()
    {
        _doorCamera.Prioritize();
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void EnablePlayerChangeViewAccess()
    {
        _canPlayerChangeView = true;
    }
    public void DisablePlayerChangeViewAccess()
    {
        _canPlayerChangeView = false;
    }
}
