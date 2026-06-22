using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class AutoClicker : MonoBehaviour
{
    [SerializeField]
    [Tooltip("自動クリックを実行する間隔（秒）です")]
    private float _intervalSeconds = 1.0f; // 自動クリックの実行間隔を保持する変数です

    [SerializeField]
    [Tooltip("これ以上速くならない自動クリックの間隔の限界値（秒）です")]
    private float _minIntervalSeconds = 0.1f; // 最速の間隔を制限するための変数です

    [SerializeField]
    [Tooltip("ボタンを押したときに短縮する秒数です")]
    private float _speedUpAmount = 0.1f; // 1回のクリックでどれだけ加速するかを保持する変数です

    [SerializeField]
    [Tooltip("強化に必要な初期スコア")]
    private float _targetScore = 5.0f; // 強化に必要な初期スコアを保持する変数です

    [SerializeField]
    [Tooltip("次強化必要スコア倍率")]
    private float _targetScoreMultiplier = 2.0f; // 次の強化に必要なスコアの倍率を保持する変数です

    [SerializeField]
    [Tooltip("次の強化に必要なスコア（コスト）を表示するためのUIテキストです")]
    private TextMeshProUGUI _targetScoreText; // 画面上のコストテキストUIと紐付けるための変数です

    [SerializeField]
    [Tooltip("現在のクリック速度（n/s）を表示するためのUIテキストです")]
    private TextMeshProUGUI _speedText; // 画面上の速度テキストUIと紐付けるための変数です

    [SerializeField]
    [Tooltip("この機能の強化用UIボタンです（限界時に無効化するために使用します）")]
    private Button _upgradeButton; // 画面上のボタンコンポーネントと紐付けるための変数です

    private bool _isActive = false; // 現在自動クリックが有効かどうかを表す内部のフラグです（初期値はOFFのfalse固定です）
    private Coroutine _autoClickCoroutine; // 実行中のコルーチンを保持して制御するための変数です
    private float _isScore; // 現スコア確認用仮置き変数です

    private void Start()
    {
        UpdateTargetScoreUI(); // ゲーム開始時に最初の必要スコアを画面に表示します
        UpdateSpeedUI(); // ゲーム開始時に最初のクリック速度を画面に表示します
    }

    private void Update()
    {
        UpdateButtonInteractable();
    }

    private void UpdateButtonInteractable()
    {
        if (_upgradeButton is null) return;

        // すでに限界まで加速しているなら、ボタンは強制的に押せなくする
        if (_isActive && _intervalSeconds <= _minIntervalSeconds)
        {
            _upgradeButton.interactable = false;
            return;
        }

        // ScoreManager.Instance.Score から現在のスコアを確認
        int _currentScore = ScoreManager.instance.Score;

        // 現在のスコアが必要スコア（_targetScore）以上ならボタンをONに、足りなければOFF（グレーアウト）にする
        _upgradeButton.interactable = (_currentScore >= _targetScore);
    }

    // UIのボタンが押されたときに呼び出される、有効化および加速を行うメソッドです
    public void AccelerateAutoClick()
    {
        // 現在スコアが目標スコアより上回ってない場合無効
        if (ScoreManager.instance.Score < _targetScore) return;

        // 購入した分のスコア（コスト）を消費して引く
        ScoreManager.instance.Score -= Mathf.FloorToInt(_targetScore);

        if (!_isActive) // まだ自動クリックが有効化されていない場合の処理です
        {
            _isActive = true; // 状態を有効化（true）に更新します

            if (_autoClickCoroutine == null) // すでにコルーチンが走っていないか安全のために確認します
            {
                _autoClickCoroutine = StartCoroutine(AutoClickRoutine()); // 自動クリックのコルーチンを開始し、制御用変数に記憶します
                Debug.Log($"AutoClicker「有効化されました」現在の間隔: {_intervalSeconds}秒"); // 有効化と初期速度をコンソールに通知します
            }
        }
        else // すでに有効化されている（2回目以降にボタンが押された）場合の処理です
        {
            // 現在の間隔から設定された秒数を引き、限界値より小さくならないように制限します
            _intervalSeconds = Mathf.Max(_minIntervalSeconds, _intervalSeconds - _speedUpAmount);

            Debug.Log($"AutoClicker「加速しました」現在の間隔: {_intervalSeconds}秒"); // 加速した現在の間隔をコンソールに通知します
        }

        _targetScore = _targetScore * _targetScoreMultiplier; // 次の強化に必要なスコアを倍率に基づいて引き上げます

        UpdateTargetScoreUI(); // スコアや設定が変動したのでUIの表示を更新します
        UpdateSpeedUI(); // 速度が変動したのでUIの表示を更新します
    }

    // 必要スコア（コスト）の表示を最新の状態に更新するメソッドです
    private void UpdateTargetScoreUI()
    {
        if (_targetScoreText != null) // テキストUIがインスペクターで正しくセットされているか確認します
        {
            if (_isActive && _intervalSeconds <= _minIntervalSeconds) // 起動済みであり、かつ現在の間隔が限界値以下に達している場合の処理です
            {
                _targetScoreText.text = "Cost: MAX"; // コスト表示を「MAX」に書き換えます

                if (_upgradeButton != null) // ボタンの参照がインスペクターで正しくセットされているか確認します
                {
                    _upgradeButton.interactable = false; // ボタンを非活性（グレーアウトして押せない状態）にします
                }
            }
            else // まだ限界値に達していない通常時の処理です
            {
                _targetScoreText.text = $"Cost: {_targetScore} Points"; // テキストUIの文字をいつものコスト表示に書き換えます
            }
        }
    }

    // 現在のクリック速度（n/s）の表示を最新の状態に更新するメソッドです
    private void UpdateSpeedUI()
    {
        if (_speedText != null) // 速度表示用のテキストUIがインスペクターで正しくセットされているか確認します
        {
            if (!_isActive) // まだ自動クリックが起動していない（速度が0の）場合の処理です
            {
                _speedText.text = $"Rate: 0/s"; // 起動前は0/sと画面に表示します
            }
            else // すでに自動クリックが起動している場合の処理です
            {
                float clicksPerSecond = 1.0f / _intervalSeconds; // 1秒を間隔で割ることで、1秒あたりのクリック回数を計算します
                _speedText.text = $"Rate: {clicksPerSecond:F1}/s"; // 計算した回数を小数点第1位まで（例：1.5/s）の形式でテキストに反映します
            }
        }
    }

    // 定期的にログを出力し続ける処理（コルーチン）です
    private IEnumerator AutoClickRoutine()
    {
        while (_isActive) // isActiveフラグがtrueである間、無限にループします
        {
            // yield returnはループのたびに現在の intervalSeconds の値を参照するため、途中で値が変わっても自動で反映されます
            yield return new WaitForSeconds(_intervalSeconds); // 最新の設定された秒数分、処理を待機します

            ScoreManager.instance.AddScore(1); // スコアマネージャーを通じてプレイヤーの点数を1増やします
            Debug.Log("AutoClicker「クリックしました」"); // コンソールウィンドウにメッセージを出力します
        }
    }
}