using System.Collections.Generic;
using UnityEngine;

public class TileManager : MonoBehaviour
{
    public GameObject[] tilePrefabs;
    private Transform Player;
    private float spawnZ = 0.0f;
    private float tileLength = 500;
    private int amnTilesOnScreen = 2;
    private List<GameObject> activeTiles;
    private int saveZone = 510;
    private int lastPrefabIndex = 0;
    private GameObject go;
    void Start()
    {
        activeTiles = new List<GameObject>();

        Player = GameObject.FindGameObjectWithTag("Player").transform;

        for (int i = 0; i < amnTilesOnScreen; i++)
        {
            SpawnTile();
        }

    }


    void Update()
    {
        try
        {
            if (Player.position.z - saveZone > (spawnZ - amnTilesOnScreen * tileLength))
            {
                SpawnTile();
                DeleateTile();
            }
        }
        catch (System.Exception)
        {

            return;
        }
        
    }

    private void SpawnTile(int prefabIndex = -1)
    {
        
        go = Instantiate(tilePrefabs[RandomPrefabIndex()]) as GameObject;
        go.transform.SetParent(transform);
        go.transform.position = Vector3.forward * spawnZ;
        spawnZ += tileLength;

        activeTiles.Add(go);
    }

    private void DeleateTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }

    private int RandomPrefabIndex()
    {
        if (tilePrefabs.Length <= 1)
            return 0;

        int randomIndex = lastPrefabIndex;
        while (randomIndex == lastPrefabIndex)
        {
            randomIndex = Random.Range(0, tilePrefabs.Length);
        }

        lastPrefabIndex = randomIndex;
        return randomIndex;
    }
}
