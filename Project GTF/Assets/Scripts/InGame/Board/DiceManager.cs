// 작성일: 26.12.21
// 책임: 주사위를 굴리고 그 값을 반환하는 스크립트

using System.Threading.Tasks;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    [SerializeField] private Dice _mainDice;
    [SerializeField] private Dice _extraDice;

    [Tooltip("상대가 위기일 때 3~4가 나올 확률. 평소에는 0.5")]
    [SerializeField, Range(0f, 1f)] private float _dangerHighChance = 0.9f;

    // 상대용 주사위 값. 위기일 때는 3~4가 더 잘 나온다
    public async Task<int> GetDiceNumber(bool isInDanger)
    {
        if (isInDanger)
        {
            return Random.value < _dangerHighChance ? Random.Range(3, 5) : Random.Range(1, 3);
        }
        return Random.Range(1, 5);
    }

    public Task<int> RollMainDice()
    {
        return _mainDice.Roll();
    }

    public Task<int> RollExtraDice()
    {
        return _extraDice.Roll();
    }

    public void CancelExtraDice()
    {
        _extraDice.CancelRoll();
    }
}
