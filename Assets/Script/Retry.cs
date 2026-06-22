using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    void Update()
    {
        // -- 以下、[R]キーで、シーン再読み込みの処理 --
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            // 現在のシーン名を取得
            string sceneName = SceneManager.GetActiveScene().name;
            // シーンを読み込む
            SceneManager.LoadScene(sceneName);
        }
    }
}