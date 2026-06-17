using UnityEngine;

public class MosquitoSpawner : MonoBehaviour
{
    // さっき作った「蚊のブロック（Cube）」をここに登録する
    public GameObject Mosquito;

    // 蚊が新しく湧く間隔（秒）
    public float spawnInterval = 1.5f;

    // 蚊が湧く3D空間の範囲（インスペクターからいじれるで！）
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = -3f;
    public float maxY = 3f;

    // カメラの前に出したいからZ位置を固定（カメラがZ:-5なら、Z:0くらいがちょうどいい）
    public float spawnZ = 0f;

    void Start()
    {
        // ゲームが始まったら、spawnInterval秒ごとに「SpawnMosquito」をずっと繰り返し実行する
        InvokeRepeating("SpawnMosquito", 0.5f, spawnInterval);
    }

    void SpawnMosquito()
    {
        // 決めた範囲の中から、ランダムなXとYの位置を計算する
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(randomX, randomY, spawnZ);

        // 指定したランダムな位置に、蚊（Cube）を実体化（生成）する！
        Instantiate(Mosquito, spawnPosition, Quaternion.identity);
    }
}