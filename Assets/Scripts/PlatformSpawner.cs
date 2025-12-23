using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject platformPrefab;
    void Start()
    {
        Vector3 SpawnerPos = new Vector3();

        for (int i = 0; i < 10; i++)
        {
            SpawnerPos.x = Random.Range(-2, 2);
            SpawnerPos.y += Random.Range(1f, 1.5f);

            Instantiate(platformPrefab, SpawnerPos, Quaternion.identity);
        }
    }
}
