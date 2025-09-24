using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Math = Unity.Mathematics.Geometry.Math;
using Random = UnityEngine.Random;

public class EnemySpawnManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> patrolPoints;
    [SerializeField] private GameObject enemyPrefab;
    public void SpawnEnemy()
    {
        Transform spawnPoint = patrolPoints[Random.Range(0, patrolPoints.Count)].transform;
        Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}
