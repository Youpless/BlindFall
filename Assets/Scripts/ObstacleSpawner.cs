using UnityEngine;

namespace EmiGame
{
    [System.Serializable]
    public class ObstaclePattern
    {
        public int lane;
        public float spawnTime;
    }

    public class ObstacleSpawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject obstaclePrefab;
        [SerializeField] private LaneSystem laneSystem;

        [Header("Spawn Settings")]
        [SerializeField] private float spawnDistance = 10f;
        [SerializeField] private ObstaclePattern[] levelPattern;

        [Header("Auto Generate Pattern")]
        [SerializeField] private bool useAutoGenerate = true;
        [SerializeField] private float levelDuration = 30f;
        [SerializeField] private float minSpawnInterval = 2f;
        [SerializeField] private float maxSpawnInterval = 4f;

        private float levelStartTime;
        private int currentPatternIndex;
        private bool levelComplete;

        private void Start()
        {
            if (laneSystem == null)
            {
                laneSystem = FindFirstObjectByType<LaneSystem>();
            }

            if (useAutoGenerate)
            {
                GenerateRandomPattern();
            }

            levelStartTime = Time.time;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                return;
            }

            if (levelComplete) return;

            float elapsedTime = Time.time - levelStartTime;

            while (currentPatternIndex < levelPattern.Length && 
                   levelPattern[currentPatternIndex].spawnTime <= elapsedTime)
            {
                SpawnObstacle(levelPattern[currentPatternIndex].lane);
                currentPatternIndex++;
            }

            if (currentPatternIndex >= levelPattern.Length && !levelComplete)
            {
                levelComplete = true;
                Invoke(nameof(CheckLevelComplete), 5f);
            }
        }

        private void SpawnObstacle(int laneIndex)
        {
            if (obstaclePrefab == null)
            {
                Debug.LogError("Obstacle prefab not assigned in ObstacleSpawner!");
                return;
            }

            if (laneSystem == null)
            {
                Debug.LogError("LaneSystem not assigned in ObstacleSpawner!");
                return;
            }

            Vector3 spawnPosition = laneSystem.GetLanePosition(laneIndex);
            spawnPosition.y = spawnDistance;

            GameObject obstacleObj = Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
            Obstacle obstacle = obstacleObj.GetComponent<Obstacle>();
            
            if (obstacle != null)
            {
                obstacle.SetTargetLane(laneIndex);
            }
            else
            {
                Debug.LogError("Obstacle prefab missing Obstacle script!");
            }
        }

        private void GenerateRandomPattern()
        {
            if (laneSystem == null)
            {
                Debug.LogError("Cannot generate pattern: LaneSystem is null");
                return;
            }

            int patternCount = Mathf.FloorToInt(levelDuration / ((minSpawnInterval + maxSpawnInterval) / 2f));
            levelPattern = new ObstaclePattern[patternCount];

            float currentTime = 2f;

            for (int i = 0; i < patternCount; i++)
            {
                levelPattern[i] = new ObstaclePattern
                {
                    lane = Random.Range(0, laneSystem.LaneCount),
                    spawnTime = currentTime
                };

                currentTime += Random.Range(minSpawnInterval, maxSpawnInterval);
            }

            Debug.Log($"Generated {patternCount} obstacles over {levelDuration} seconds");
        }

        private void CheckLevelComplete()
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsGameOver)
            {
                GameManager.Instance.CompleteLevel();
            }
        }
    }
}
