using System.Collections;
using UnityEngine;

public class AutoClicker : MonoBehaviour
{
    [SerializeField]
    [Tooltip("自動クリックを実行する間隔（秒）です")]
    private float intervalSeconds = 1.0f; // 自動クリックの実行間隔を保持する変数です

    [SerializeField]
    [Tooltip("これ以上速くならない自動クリックの間隔の限界値（秒）です")]
    private float minIntervalSeconds = 0.1f; // 最速の間隔を制限するための変数です

    [SerializeField]
    [Tooltip("ボタンを押したときに短縮する秒数です")]
    private float speedUpAmount = 0.1f; // 1回のクリックでどれだけ加速するかを保持する変数です

    private bool isActive = false; // 現在自動クリックが有効かどうかを表す内部のフラグです（初期値はOFFのfalse固定です）
    private Coroutine autoClickCoroutine; // 実行中のコルーチンを保持して制御するための変数です

    private void Update()
    {
        AccelerateAutoClick(); // テスト用にStartメソッドで初期起動を行っています
    }

    // UIのボタンが押されたときに呼び出される、有効化および加速を行うメソッドです
    public void AccelerateAutoClick()
    {
        if (!isActive) // まだ自動クリックが有効化されていない場合の処理です
        {
            isActive = true; // 状態を有効化（true）に更新します

            if (autoClickCoroutine == null) // すでにコルーチンが走っていないか安全のために確認します
            {
                autoClickCoroutine = StartCoroutine(AutoClickRoutine()); // 自動クリックのコルーチンを開始し、制御用変数に記憶します
                Debug.Log($"AutoClicker「有効化されました」現在の間隔: {intervalSeconds}秒"); // 有効化と初期速度をコンソールに通知します
            }
        }
        else // すでに有効化されている（2回目以降にボタンが押された）場合の処理です
        {
            // 現在の間隔から設定された秒数を引き、限界値より小さくならないように制限します
            intervalSeconds = Mathf.Max(minIntervalSeconds, intervalSeconds - speedUpAmount);

            Debug.Log($"AutoClicker「加速しました」現在の間隔: {intervalSeconds}秒"); // 加速した現在の間隔をコンソールに通知します
        }
    }

    // 定期的にログを出力し続ける処理（コルーチン）です
    private IEnumerator AutoClickRoutine()
    {
        while (isActive) // isActiveフラグがtrueである間、無限にループします
        {
            // yield returnはループのたびに現在の intervalSeconds の値を参照するため、途中で値が変わっても自動で反映されます
            yield return new WaitForSeconds(intervalSeconds); // 最新の設定された秒数分、処理を待機します

            Debug.Log("AutoClicker「クリックしました」"); // コンソールウィンドウにメッセージを出力します
        }
    }
}