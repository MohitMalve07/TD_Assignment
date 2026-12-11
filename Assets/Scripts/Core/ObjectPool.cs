using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool instance;

    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();
    private readonly Dictionary<float, WaitForSeconds> waitCache = new Dictionary<float, WaitForSeconds>();

    public static ObjectPool Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("ObjectPool");
                instance = go.AddComponent<ObjectPool>();
            }

            return instance;
        }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null)
        {
            return null;
        }

        if (!pools.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
        }

        GameObject obj = null;
        while (queue.Count > 0 && obj == null)
        {
            obj = queue.Dequeue();
        }

        if (obj == null)
        {
            obj = Instantiate(prefab, position, rotation);
            instanceToPrefab[obj] = prefab;
        }
        else
        {
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
        }

        return obj;
    }

    public void Return(GameObject obj)
    {
        if (obj == null || !obj.activeSelf)
        {
            return;
        }

        if (!instanceToPrefab.TryGetValue(obj, out GameObject prefab))
        {
            Destroy(obj);
            return;
        }

        obj.SetActive(false);

        if (!pools.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
        }

        queue.Enqueue(obj);
    }

    public void ReturnAfter(GameObject obj, float delay)
    {
        if (obj == null)
        {
            return;
        }

        StartCoroutine(ReturnAfterRoutine(obj, delay));
    }

    IEnumerator ReturnAfterRoutine(GameObject obj, float delay)
    {
        if (!waitCache.TryGetValue(delay, out WaitForSeconds wait))
        {
            wait = new WaitForSeconds(delay);
            waitCache[delay] = wait;
        }

        yield return wait;
        Return(obj);
    }
}
