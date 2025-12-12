using UnityEngine;

public class ObjestSpwner : MonoBehaviour
{
    // 障害物
    public GameObject obstaclePrefab;
    // 得点オブジェクト
    public GameObject scorePrefab;
    // スポーン位置をまとめて管理
    public Transform[] spawnPoints;
    // 障害物を出現させる時間間隔
    public float spawnInterval = 2.0f;
    // 障害物の速さ
    public float objectSpeed = 5.0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // ゲーム開始時に呼ばれる関数
    void Start()
    {
        // 一定時間ごとに呼び出す
        InvokeRepeating(nameof(SpawnObject),1f,spawnInterval);
    }

    // 障害物を出現させる関数
    void SpawnObject()
    {
        int randomIndex = Random.Range(0,spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];
        GameObject obj;
        // どれくらいの確率で障害物が飛ぶのか
        float rand = Random.value;
        if(rand < 0.45f){
            obj = Instantiate(obstaclePrefab,spawnPoint.position,Quaternion.identity);
        }
        else{
            obj = Instantiate(scorePrefab,spawnPoint.position,Quaternion.identity);
        }
        obj.GetComponent<Rigidbody>().linearVelocity = Vector3.forward * objectSpeed;
        Destroy(obj,10.0f);
    }
    
}
