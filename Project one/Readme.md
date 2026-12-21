[[← Challenge 10 Game 항목으로 돌아가기]](../Readme.md)

<p align="center">
    <img src="../ReadmeImages/closecall_cover_630x500.png" width="500">
</p>

## 게임 소개

'Close Call'은 하늘에서 떨어지는 공을 아슬아슬하게 피하는 게임입니다.

|     |     |
| :---: | :--- |
|개발 기간 | 2026.12.05 ~ 12.16 (12일) |
| 엔진 | Unity 6.6 (6000.6.10f1), 2D URP |
| 인원 | 1인 |
| 장르 | 2D · Pixel · Arcade · 회피 |
| 플랫폼 | WebGL |
| 링크 | [[기획 페이지]](https://app.notion.com/p/Project-CloseCall-42c245c362b080dcaa93f09e0f30f3c7?source=copy_link) · [[itch.io 플레이 링크]](https://yangsamuel726.itch.io/close-call) |

## 핵심 문제 해결

### 해상도와 상관없이 같은 난이도

**[문제]** \
게임 개발 초기에 하늘에서 떨어지는 공은 그 스폰 범위가 해상도의 가로 길이만큼이었습니다. 화면의 해상도가 달라지면 가로 길이가 달라지지만 공의 스폰 간격은 동일하기에 같은 게임이어도 해상도에 따라 난이도가 크게 달라지는 문제가 있었습니다.

<p align="center">
<img src="./PortfolioImages/CloseCall_01_문제정의_01.png" width=500>
</p>

**[해결]** \
해상도가 아닌 월드에 고정된 플레이 영역을 지정하여 어느 해상도에서도 동일한 난이도를 체감할 수 있도록 하였습니다.



**[다른 대안]** \
위의 해결 방법 말고 다른 방법들도 있었습니다.



[[← Challenge 10 Game 항목으로 돌아가기]](../Readme.md)