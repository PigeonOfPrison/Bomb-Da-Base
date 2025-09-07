using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size = 1;
    }

    public List<Pool> pools;
    public Dictionary<string, Queue<GameObject>> poolDictionary;
    public static ObjectPooler instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        poolDictionary = new();
        //Queue<GameObject> objectPool = new();

        foreach (Pool pool in pools)
        {
            InstantiatePool(pool);
        }
        
    }

    private void InstantiatePool(Pool pool)
    {
        Queue<GameObject> objectPool = new();

        for (int i = 0; i < pool.size; i++)
        {
            GameObject obj = Instantiate(pool.prefab);
            obj.SetActive(false);
            objectPool.Enqueue(obj);
        }
        poolDictionary.Add(pool.tag, objectPool);
        Debug.Log($"Created new Pool of GameObject with tag {pool.tag}");
        
    }

    public int CreatePool(string tag, GameObject prefab, int size)
    {
        Pool pool = new()
        {
            tag = tag,
            prefab = prefab,
            size = size
        };
        pools.Add(pool);
        InstantiatePool(pool);
        return pools.Count - 1;
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.Log($"Pool with tag {tag} doesn't exist! Make sure the spelling is ok");
            return null;
        }
        GameObject obj = poolDictionary[tag].Dequeue();
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);

        poolDictionary[tag].Enqueue(obj);
        return obj;
    }

}
