using UnityEngine;

public class GroundGenerator : MonoBehaviour
{
    public GameObject groundPrefab;  // 地面プレハブ
    public Transform player;         // プレイヤー参照
    public float groundWidth = 10f;  // 地面1枚の幅
    public int groundCount = 3;      // 初期に並べる枚数
    public float minY = -4f;         // 地面の最小高さ
    public float maxY = -2f;         // 地面の最大高さ

    private float nextSpawnX = 0f;

    void Start()
    {
        // 最初に数枚生成
        for (int i = 0; i < groundCount; i++)
        {
            SpawnGround();
        }
    }

    void Update()
    {
        // プレイヤーが近づいたら新しい地面を生成
        if (player.position.x + (groundWidth * 2) > nextSpawnX)
        {
            SpawnGround();
        }
    }

    void SpawnGround()
    {
        // ランダムな高さを決定
        float randomY = Random.Range(minY, maxY);

        // 新しい地面を生成
        GameObject newGround = Instantiate(
            groundPrefab,
            new Vector2(nextSpawnX, randomY),
            Quaternion.identity
        );

        // 次の地面のX位置を更新
        nextSpawnX += groundWidth + Random.Range(0f, 2f);

        // 古い地面は時間経過で削除（メモリ対策）
        Destroy(newGround, 10f);
    }
}
