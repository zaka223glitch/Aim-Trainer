// Dit is de script die spawnt targets. Elke 5 score wordt het sneller.

using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;

    public float spawnTime = 1.5f;
    float currentSpawnTime;

    int lastScoreStep = 0;

    void Start()
    {
        currentSpawnTime = spawnTime;
        InvokeRepeating(nameof(SpawnTarget), 1f, currentSpawnTime);
    }

    void Update()
    {
        int scoreStep = GameManager.Instance.GetScore() / 5;

        if (scoreStep > lastScoreStep)
        {
            lastScoreStep = scoreStep;

            currentSpawnTime -= 0.2f;

            if (currentSpawnTime < 0.5f)
                currentSpawnTime = 0.5f;

            CancelInvoke();
            InvokeRepeating(nameof(SpawnTarget), 0f, currentSpawnTime);
        }
    }

    void SpawnTarget()
    {
        float x = Random.Range(-7f, 7f);
        float y = Random.Range(-3.5f, 3.5f);

        Instantiate(targetPrefab, new Vector3(x, y, 0f), Quaternion.identity);
    }
}