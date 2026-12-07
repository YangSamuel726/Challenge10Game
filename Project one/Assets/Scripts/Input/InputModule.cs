// - 작성일: 26.12.07
// - 책임: 입력을 읽어 매 틱 입력 구조체로 정리하는 클래스

using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class InputModule : MonoBehaviour
{
    private static InputState _state;
    public static InputState State { get => _state; }

    [SerializeField] private InputActionReference _moveInputAction;

    public void Start()
    {
        DontDestroyOnLoad(this);
    }

    public void Update()
    {
        // 매 틱 입력 구조체 갱신
        InputState newState = new InputState();

        ReadMoveInput(ref newState);

        _state = newState;
    }

    private void ReadMoveInput(ref InputState inputState)
    {
        inputState.Move = _moveInputAction.action.ReadValue<Vector2>();
    }
}

public struct InputState
{
    public Vector2 Move;
}