using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using System.Collections;
// public enum SpawnCountMode
// {
//     Fixed,
//     FillZone,
//     RandomRange
// }
public class RandomSpawnZone2D : MonoBehaviour
{
    [Header("Zone")]
    [Tooltip("Collider that defines the spawn area. Any 2D collider works: box, circle, polygon.")]
    [FormerlySerializedAs("colliderZone")]
    [SerializeField] private Collider2D zoneCollider;

    [Header("What to spawn")]
    [FormerlySerializedAs("objectSpawn")]
    [SerializeField] private GameObject prefabToSpawn;

    [Header("How many")]
    [FormerlySerializedAs("countMode")]
    [Tooltip("Fixed: exact amount. FillZone: spawn until there is no free space. RandomRange: random amount between min and max.")]
    [SerializeField] private SpawnCountMode spawnCountMode;

    [FormerlySerializedAs("count")]
    [Tooltip("Used in Fixed mode.")]
    [SerializeField] private int fixedCount = 5;

    [FormerlySerializedAs("minCount")]
    [Tooltip("Used in RandomRange mode.")]
    [SerializeField] private int randomMinCount = 3;

    [FormerlySerializedAs("maxCount")]
    [Tooltip("Used in RandomRange mode. This value is included.")]
    [SerializeField] private int randomMaxCount = 10;

    [Header("Free space check")]
    [FormerlySerializedAs("sizeCheck")]
    [Tooltip("Size of the empty area required around each new object.")]
    [SerializeField] private float freeSpaceRadius;
    [SerializeField, Min(0f)] private float minDistance;

    [FormerlySerializedAs("layer")]
    [Tooltip("Layers that count as occupied. Do not include the layer of the zone itself.")]
    [SerializeField] private LayerMask blockingLayers;

    private const int MaxFailsInRow = 20;
    private const int MaxSpawnLimit = 10000;
    private List<Vector2> _spawnedPoints = new List<Vector2>();
    private List<GameObject> _spawnedObject = new List<GameObject>();

    private void Awake()
    {
        if (zoneCollider == null)
        {
            Debug.LogError("Zone collider is not assigned on object " + gameObject.name);
            return;
        }
         StartCoroutine(Spawn());
    }
    private void OnDrawGizmosSelected()
    {
        if (zoneCollider == null) return;
        Bounds bounds = zoneCollider.bounds;
        Vector3 center = bounds.center;
        Gizmos.color = new Color(1f, 0.6f, 0f, 0.9f);
        Gizmos.DrawWireSphere(center, freeSpaceRadius);
        foreach (Vector2 p in _spawnedPoints) Gizmos.DrawWireSphere(p, freeSpaceRadius);
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (_spawnedObject.Count > 0)
            {
                for (int i = 0; i < _spawnedObject.Count; i++) Destroy(_spawnedObject[i]);
                _spawnedObject.Clear();
                _spawnedPoints.Clear();
            }
           StartCoroutine(Spawn());
        }
    }
    public IEnumerator Spawn()
    {
        if (spawnCountMode == SpawnCountMode.FillZone) SpawnUntilFull();
        else SpawnTargetCount();
        yield return new WaitForSeconds(0.1f);
    }
    private void SpawnUntilFull()
    {
        int fails = 0;
        int spawned = 0;
        while (fails < MaxFailsInRow && spawned < MaxSpawnLimit)
        {
            if (TryGetRandomPoint(out Vector2 point))
            {
                GameObject obj = Instantiate(prefabToSpawn, point, prefabToSpawn.transform.rotation);
                Physics2D.SyncTransforms();
                fails = 0;
                spawned++;
                _spawnedPoints.Add(point);
                _spawnedObject.Add(obj);
            }
            else fails++;
        }
    }

    private void SpawnTargetCount()
    {
        int targetCount = GetTargetCount();
        int spawned = 0;
        for (int i = 0; i < targetCount && spawned < MaxSpawnLimit; i++)
        {
            if (TryGetRandomPoint(out Vector2 point))
            {
                GameObject obj = Instantiate(prefabToSpawn, point, prefabToSpawn.transform.rotation);
                Physics2D.SyncTransforms();
                spawned++;
                _spawnedPoints.Add(point);
                _spawnedObject.Add(obj);
            }
            else break;
        }

        if (spawned < targetCount)
        {
            Debug.LogWarning("Zone " + gameObject.name + ": spawned " + spawned + " of " + targetCount
                + ". Not enough space: decrease the distance between objects, increase the zone size, or reduce the target count.");
        }
    }

    private bool TryGetRandomPoint(out Vector2 point)
    {
        Vector2 min = zoneCollider.bounds.min;
        Vector2 max = zoneCollider.bounds.max;
        for (int i = 0; i < 20; i++)
        {
            Vector2 randomPoint = new Vector2(
                    Random.Range(min.x, max.x),
                    Random.Range(min.y, max.y));
            if (!zoneCollider.OverlapPoint(randomPoint)) continue;
            if (_spawnedPoints.Count > 0 && !CanDistance(randomPoint)) continue;
            if (Physics2D.OverlapCircle(randomPoint, freeSpaceRadius, blockingLayers) != null) continue;
            point = randomPoint;
            return true;
        }
        point = Vector2.zero;
        return false;
    }

    private bool CanDistance(Vector2 point)
    {
        for (int i = 0; i < _spawnedPoints.Count; i++) if (Vector2.Distance(_spawnedPoints[i], point) < minDistance) return false;
        return true;
    }

    private int GetTargetCount()
    {
        if (spawnCountMode == SpawnCountMode.Fixed) return fixedCount;
        return Random.Range(randomMinCount, randomMaxCount + 1);
    }
}
