using UnityEngine;
using System.Collections;

public class AutoClicker : MonoBehaviour
{
    [SerializeField]
    [Tooltip("自動クリックを実行する間隔（秒）です")]
    private float intervalSeconds = 1.0f; // 自動クリックの実行間隔を保持する変数です

    [SerializeField]
    [Tooltip("初期状態で自動クリックを有効にするかどうかの設定です")]
    private bool isActiveAtStart = false; // ゲーム開始時に最初から起動しておくかを決めるフラグです

    private bool isActive = false; // 現在自動クリックが有効かどうかを表す内部のフラグです
    private Coroutine autoClickCoroutine; // 実行中のコルーチンを保持して制御するための変数です

    private void Start()
    {
        if (isActiveAtStart) // 初期状態で有効に設定されているか確認します
        {
            SetAutoClickActive(true); // 有効に設定されている場合は自動クリックを開始します
        }
    }

    // 外部のスクリプトから自動クリックのON/OFFを設定するための公開メソッドです
    public void SetAutoClickActive(bool active)
    {
        if (isActive == active) return; // 現在の状態と要求された状態が同じ場合は、二重処理を防ぐため何もしません

        isActive = active; // 状態を新しい値に更新します

        if (isActive) // 有効化（ON）が要求された場合の処理です
        {
            if (autoClickCoroutine == null) // すでにコルーチンが走っていないか安全のために確認します
            {
                autoClickCoroutine = StartCoroutine(AutoClickRoutine()); // 自動クリックのコルーチンを開始し、制御用変数に記憶します
                Debug.Log("AutoClicker「有効化されました」"); // 有効化されたことをコンソールに通知します
            }
        }
        else // 無効化（OFF）が要求された場合の処理です
        {
            if (autoClickCoroutine != null) // 実行中のコルーチンが存在するか確認します
            {
                StopCoroutine(autoClickCoroutine); // 記憶していたコルーチンを強制停止します
                autoClickCoroutine = null; // 変数を空にして参照をクリアします
                Debug.Log("AutoClicker「無効化されました」"); // 無効化されたことをコンソールに通知します
            }
        }
    }

    // 現在自動クリックが有効かどうかを外部から確認するための公開メソッドです
    public bool IsAutoClickActive()
    {
        return isActive; // 現在の有効状態（true/false）をそのまま返します
    }

    // 指定された間隔ごとにログを出力し続ける処理（コルーチン）です
    private IEnumerator AutoClickRoutine()
    {
        while (isActive) // isActiveフラグがtrueである間、ループを維持します
        {
            yield return new WaitForSeconds(intervalSeconds); // 設定された秒数分、処理を待機します

            Debug.Log("AutoClicker「クリックしました」"); // コンソールウィンドウにメッセージを出力します
        }
    }
}