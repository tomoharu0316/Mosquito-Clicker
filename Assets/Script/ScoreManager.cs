using UnityEngine;
using TMPro; 

public class ScoreManager : MonoBehaviour
{
    // どこからでも点数をいじれるようにする設定（シングルトン）
    public static ScoreManager instance;

    // 実際の点数を記憶しておく変数
    private int score = 0;
    public int Score
    {
        // 読み込み時は、奥にある実際の点数（_score）を返す
        get => score;
        // 外部から値が書き換えられたら、点数を更新して画面のUIも自動で書き換える
        set
        {
            score = value;
            UpdateScoreUI();
        }
    }

    [SerializeField] private TextMeshProUGUI scoreText;

    void Awake()
    {
        if (instance == null) { instance = this; }
    }

    void Start()
    {
        // ゲーム開始時に、画面の表示を最新にする（0点表示）
        UpdateScoreUI();
    }

    // 蚊が潰されたときに呼び出される関数
    public void AddScore(int amount)
    {
        score += amount;    // 点数を増やす
        UpdateScoreUI();   
    }

  
    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            // scoreTextの文字を「〇〇 点」に変更する
            scoreText.text = $"{score} Point";
        }
        else
        {
            Debug.LogWarning("no set");
        }
    }
}