// 작성일: 26.12.23
// 책임: 시작 메시지 카드를 짚고 보여주는 스크립트

using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartMessageCard : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _outLine;
    [SerializeField] private Button _startGameButton;

    [SerializeField] private float _cameraCardDistance = 10f;
    [SerializeField] private float _arriveCardToCameraTime = 0.5f;

    [SerializeField] private EventSO _cardStartButtonEvent;

    [SerializeField] private AudioSource _messageCardUpPlayer;

    private bool _isZoomedIn = false;

    private Coroutine _zoomedInCoroutine;

    private void Start()
    {
        _startGameButton.gameObject.SetActive(false);
        _startGameButton.onClick.AddListener(OnStartGame);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        Debug.Log($"[{GetType()}]: Is Clicked");

        _zoomedInCoroutine = StartCoroutine(ZoomedIn());
    }

    private async void OnStartGame()
    {
        _startGameButton.gameObject.SetActive(false);
        await BurnCard();

        _isZoomedIn = false;
        gameObject.SetActive(false);
        StopCoroutine(_zoomedInCoroutine);

        _cardStartButtonEvent.Invoke();
    }

    private IEnumerator ZoomedIn()
    {
        _isZoomedIn = true;
        _outLine.SetActive(false);
        _startGameButton.gameObject.SetActive(true);

        _messageCardUpPlayer.Play();

        Transform cameraTF = Camera.main.transform;
        float elapsedTime = 0f;
        while (elapsedTime < _arriveCardToCameraTime)
        {
            float t = Mathf.SmoothStep(0, 1, elapsedTime / _arriveCardToCameraTime);
            Vector3 endPos = cameraTF.position + (cameraTF.forward * _cameraCardDistance);
            Quaternion endRotation = Quaternion.LookRotation(cameraTF.forward);

            transform.position = Vector3.Lerp(transform.position, endPos, t);
            transform.rotation = Quaternion.Slerp(transform.rotation, endRotation, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        while (_isZoomedIn == true)
        {
            Vector3 endPos = cameraTF.position + (cameraTF.forward * _cameraCardDistance);
            Quaternion endRotation = Quaternion.LookRotation(cameraTF.forward);

            transform.position = endPos;
            transform.rotation = endRotation;
            yield return null;
        }
    }

    private async Task BurnCard()
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_isZoomedIn == true)
        {
            return;
        }

        _outLine.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _outLine.SetActive(false);
    }
}
