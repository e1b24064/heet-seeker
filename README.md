# HEAT SEEKER

「暖まると見つかる」一人称ホラーゲームです。猛吹雪で停電した洋館から、除雪車を動かして脱出します。
火がないと凍えますが、火を点けると、熱を求める「The Guest」が寄ってきます。

個人で制作中です。

## 動かし方

- Unity 2022.3.9f1（Built-in Render Pipeline）
- `HeatSeaker` フォルダをUnityで開き、`Assets/_HeatSeeker/Scenes/Title` を再生します
- カメラの画面効果に、Asset Storeの「PSX Shader Kit」を使っています。再配布できないため、リポジトリには入れていません

## 操作

| キー | 動き |
|---|---|
| WASD / マウス | 移動 / 視点 |
| 左Shift | 走る |
| 1・2・3 | 持ち替える |
| E | 拾う、使う、開ける。凍った扉は、火の点いたライターを持って長押し |
| Q | 置く |
| 左クリック | 捕まった時に払う |

## コードの分け方

`Assets/_HeatSeeker/Scripts` の下を、役割ごとに分けています。

| フォルダ | 役割 |
|---|---|
| Guest | 敵のAI。知覚（Perception）、判断（Decision、ビヘイビアツリー）、行動（Action）に分割 |
| Player | 入力、移動、視点、持ち物の操作、捕まった時の動き |
| Items | アイテムのデータ（ScriptableObject）と、持ち物3枠の状態 |
| Interaction | 「使う」キーで調べられる物の共通の決まりと、溶ける氷 |
| Fire / Temperature | ライターと暖炉 / 体温 |
| Mansion | 館の歩ける場所と扉 |
| Flow | タイトル、導入、プレイ中、凍死、脱出の切り替え |
| Escape | 除雪車の修理、暖機、脱出 |
| UI | 照準と操作の表示（MVP） |

## 使用した素材

- **The Guestの声**：[Pocket TTS](https://huggingface.co/kyutai/pocket-tts)（Kyutai）を使い、制作者本人の声をもとに生成しました。モデルは [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) です。生成後に、声の高さと速さを変え、息と震えを加えています
- **The Guestの3Dモデル**：[Meshy](https://www.meshy.ai/) で生成しました
