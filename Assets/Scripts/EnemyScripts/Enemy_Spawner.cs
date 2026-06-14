using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spawner : MonoBehaviour
{
    public GameObject enemyPrefab; // 拖拽你的敌人预制体
    public int maxEnemies = 5; // 最大敌人数
    public float spawnRadius = 5f; // 生成半径
    public float respawnDelay = 1f; // 重生延迟

    private List<Enemy_Health> activeEnemies = new List<Enemy_Health>();

    private void OnEnable()
    {
        Enemy_Health.OnMonsterDefeated += HandleMonsterDefeated;
    }

    private void OnDisable()
    {
        Enemy_Health.OnMonsterDefeated -= HandleMonsterDefeated;
    }

    private void Start()
    {
        // 初始生成敌人
        for (int i = 0; i < maxEnemies; i++)
        {
            SpawnEnemy();
        }
    }

    private void HandleMonsterDefeated(int exp)
    {
        // 延迟重生敌人
        StartCoroutine(DelayedSpawn(respawnDelay));
    }

    private IEnumerator DelayedSpawn(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        // 在随机位置生成
        Vector3 spawnPosition = GetRandomPositionInCircle();

        // 实例化敌人
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        // 可选：设置敌人属性
        Enemy_Health enemyHealth = newEnemy.GetComponent<Enemy_Health>();
        if (enemyHealth != null)
        {
            // 可以根据玩家等级调整属性
            enemyHealth.maxHealth = 5;
            enemyHealth.expReward = 3;
        }
    }

    private Vector3 GetRandomPositionInCircle()
    {
        // 在半径为spawnRadius的圆内随机生成位置
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = transform.position + new Vector3(randomCircle.x,  randomCircle.y, 0);

        spawnPos.z = 0;

        return spawnPos;
    }
}
