using UnityEngine;
using System.Collections;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;     // 管道预制体
    public float spawnInterval = 2f;  // 每2秒生成一对管道

    void Start()
    {
        // 启动协程：每隔spawnInterval秒执行一次SpawnPipe
        StartCoroutine(SpawnRoutine());
    }
    /// <summary>
    /// 协程：可以暂停等待再继续的方法
    /// IEnumerator = 协程的返回类型
    /// </summary>
    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float randomY = Random.Range(-2f, 2f);

            // 在屏幕右边生成管道
            Vector3 spawnPos = new Vector3(8f, randomY, 0);
            Instantiate(pipePrefab, spawnPos, Quaternion.identity);
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
