using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    // どこからでも点数をいじれるようにする設定（シングルトン）
    public static ScoreManager instance;

    // 実際の点数を記憶しておく変数
    private int score = 0;

    void Awake()
    {

        if (instance == null) { instance = this; }
    }

    void Start()
    {
        // ゲーム開始時に、今のスコア（0点）をログに出す
        PrintScoreLog();
    }

    // 蚊が潰されたときに呼び出される関数
    public void AddScore(int amount)
    {
        score += amount;  // 点数を増やす
        PrintScoreLog();  // ログに報告
    }

    // コンソールログに現在のスコアを表示する関数
    void PrintScoreLog()
    {
        Debug.Log($"【現在のスコア】: {score} 点");
    }
}