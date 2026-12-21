// 작성일: 26.12.21
// 책임: 주사위를 굴리고 그 값을 반환하는 스크립트

using System.Threading.Tasks;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    public async Task<int> GetDiceNumber()
    {
        return Random.Range(1, 5);
    }
}
