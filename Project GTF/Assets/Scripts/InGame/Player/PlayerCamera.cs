// 작성일: 26.12.21
// 책임: 플레이어 카메라의 값을 게임 상황에 따라 조절하는 스크립트

using Unity.Cinemachine;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private CinemachinePanTilt _panTilt;
    [SerializeField] private CinemachineInputAxisController _controller;

    [SerializeField] private float _mouseSensitivity = 0.1f;

    private float _baseFirstGain;
    private float _baseSecondGain;

    private void Start()
    {
        // 임시 마우스 민감도 설정
        _baseFirstGain = _controller.Controllers[0].Input.Gain;
        _baseSecondGain = _controller.Controllers[1].Input.Gain;

        _controller.Controllers[0].Input.Gain = _baseFirstGain * _mouseSensitivity;
        _controller.Controllers[1].Input.Gain = _baseSecondGain * _mouseSensitivity;
    }

    private void OnEnable()
    {
        // 나중에 옵션에 마우스 민감도 관련 이벤트에 함수 등록할 것
    }
    private void OnDisable()
    {
        // 나중에 옵션에 마우스 민감도 관련 이벤트에 함수 등록 해지 할 것
    }


    public void OnCameraActivate()
    {
        _panTilt.PanAxis.Value = _panTilt.PanAxis.Center;
        _panTilt.TiltAxis.Value = _panTilt.TiltAxis.Center;
    }

    public void OnCameraDeactivate()
    {

    }
}
