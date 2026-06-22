using UnityEngine;
using UnityEngine.SceneManagement; // シーン切り替えに必須の機能

public class GameStartManager : MonoBehaviour
{
    // ボタンが押されたときに呼び出される関数
    public void OnStartButtonClick()
    {
        // "GameScene" という名前のシーンに切り替える
        SceneManager.LoadScene("Stage");
    }
}