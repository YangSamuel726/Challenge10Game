// 작성일: 26.12.21
// 책임: 주사위를 굴리고 그 값을 반환하는 스크립트

using System.Threading.Tasks;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    [SerializeField] private Dice _mainDice;
    [SerializeField] private Dice _extraDice;

    // 상대용 주사위 값
    public async Task<int> GetDiceNumber()
    {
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
