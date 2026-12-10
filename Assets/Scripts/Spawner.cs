using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float minTime = 2f;
    public float maxTime = 4f;

    private void OnEnable()
    {
        minTime = Mathf.Max(0.1f, KongSettings.MinSpawnTime);
        maxTime = Mathf.Max(minTime, KongSettings.MaxSpawnTime);

        Invoke(nameof(Spawn), Random.Range(minTime, maxTime));
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void Spawn()
    {
        Instantiate(prefab, transform.position, Quaternion.identity);
        Invoke(nameof(Spawn), Random.Range(minTime, maxTime));
    }
}