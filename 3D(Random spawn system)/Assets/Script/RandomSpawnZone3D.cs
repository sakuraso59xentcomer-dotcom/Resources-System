using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
public enum SpawnCountMode
{
    Fixed,
    FillZone,
    RandomRange
}
public class RandomSpawnZone3D : MonoBehaviour
{
    [Header("Spawn Zone")]
    [Tooltip("3D Collider that defines the spawn area. Random positions are generated inside its XZ bounds and checked against its actual shape.")]
    [FormerlySerializedAs("colliderZone")]
    [SerializeField] private Collider zoneCollider;

    [Header("Spawn Prefab")]
    [Tooltip("Prefab that will be instantiated inside the spawn zone.")]
    [FormerlySerializedAs("objectSpawn")]
    [SerializeField] private GameObject prefabToSpawn;

    [Header("Spawn Count")]
    [Tooltip("Determines how many objects will be spawned.")]
    [FormerlySerializedAs("countMode")]
    [SerializeField] private SpawnCountMode spawnCountMode;

    [Tooltip("Exact number of objects to spawn. Used in Fixed mode.")]
    [FormerlySerializedAs("count")]
    [SerializeField, Min(0)] private int fixedCount = 5;

    [Tooltip("Minimum number of objects to spawn. Used in RandomRange mode.")]
    [FormerlySerializedAs("minCount")]
    [SerializeField, Min(0)] private int randomMinCount = 3;

    [Tooltip("Maximum number of objects to spawn (inclusive). Used in RandomRange mode.")]
    [FormerlySerializedAs("maxCount")]
    [SerializeField, Min(0)] private int randomMaxCount = 10;

    [Header("Spacing")]
    [Tooltip("Radius of the sphere used to check whether the spawn position is occupied by another object on the blocking layers.")]
    [FormerlySerializedAs("sizeCheck")]
    [SerializeField, Min(0f)] private float freeSpaceRadius;

    [Tooltip("Minimum distance allowed between the center positions of spawned objects.")]
    [SerializeField, Min(0f)] private float minDistance;

    [Header("Ground Detection")]
    [Tooltip("Layers that contain valid ground surfaces. A downward raycast searches these layers to determine the spawn height.")]
    [SerializeField] private LayerMask groundLayer;

    [Tooltip("Additional distance added to the zone's vertical bounds when calculating the maximum raycast length.")]
    [SerializeField, Min(0f)] private float extraRayLength;

    [Header("Spawn Position Adjustment")]
    [Tooltip("Layers that block spawning. Objects on these layers are checked using Physics.CheckSphere.")]
    [SerializeField] private LayerMask blockingLayers;

    [Tooltip("Vertical offset applied to the spawn position to slightly sink the object into the ground. Positive values move the object downward.")]
    [SerializeField, Min(0f)] private float spawnSinkDepth;

    private const int MaxFailsInRow = 20;
    private const int MaxSpawnLimit = 10000;
    private List<Vector3> _spawnedPoints = new List<Vector3>();
    private List<GameObject> _spawnedObject = new List<GameObject>();
    private float _bottomOffset;

    private void Awake()
    {
        if (zoneCollider == null)
        {
            Debug.LogError("Zone collider is not assigned on object " + gameObject.name);
            return;
        }
        CacheBottomOffset();
        Spawn();
    }
    private void OnDrawGizmos()
    {
        if (zoneCollider == null) return;
        Bounds bounds = zoneCollider.bounds;
        Vector3 center = bounds.center;
        Gizmos.color = new Color(1f, 0.6f, 0f, 0.9f);
        Gizmos.DrawWireSphere(center, freeSpaceRadius);
        foreach (Vector3 p in _spawnedPoints) Gizmos.DrawWireSphere(p, freeSpaceRadius);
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
            Spawn();
        }
    }
    public void Spawn()
    {
        if (spawnCountMode == SpawnCountMode.FillZone) SpawnUntilFull();
        else SpawnTargetCount();
    }
    private void SpawnUntilFull()
    {
        int fails = 0;
        int spawned = 0;
        while (fails < MaxFailsInRow && spawned < MaxSpawnLimit)
        {
            if (TryGetRandomPoint(out Vector3 point))
            {
                GameObject obj = Instantiate(prefabToSpawn, point, prefabToSpawn.transform.rotation);
                Physics.SyncTransforms();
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
            if (TryGetRandomPoint(out Vector3 point))
            {
                GameObject obj = Instantiate(prefabToSpawn, point, prefabToSpawn.transform.rotation);
                Physics.SyncTransforms();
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
    private bool TryGetRandomPoint(out Vector3 point)
    {
        Vector3 min = zoneCollider.bounds.min;
        Vector3 max = zoneCollider.bounds.max;
        for (int i = 0; i < 20; i++)
        {
            Vector3 randomPoint = new Vector3(
                Random.Range(min.x, max.x),
                max.y,
                Random.Range(min.z, max.z));
            Vector3 checkInZone = new Vector3(
                randomPoint.x,
                zoneCollider.bounds.center.y,
                randomPoint.z
            );
            if (zoneCollider.ClosestPoint(checkInZone) != checkInZone) continue;
            Physics.Raycast(randomPoint, Vector3.down, out RaycastHit hit, zoneCollider.bounds.size.y + extraRayLength, groundLayer);
            if (hit.collider == null) continue;
            var pos = hit.point;
            randomPoint = new Vector3(pos.x, pos.y + _bottomOffset - spawnSinkDepth, pos.z);
            if (_spawnedPoints.Count > 0 && !CanDistance(randomPoint)) continue;
            if (Physics.CheckSphere(randomPoint, freeSpaceRadius, blockingLayers)) continue;
            point = randomPoint;
            return true;
        }
        point = Vector3.zero;
        return false;
    }

    private bool CanDistance(Vector3 point)
    {
        for (int i = 0; i < _spawnedPoints.Count; i++) if (Vector3.Distance(_spawnedPoints[i], point) < minDistance) return false;
        return true;
    }

    private int GetTargetCount()
    {
        if (spawnCountMode == SpawnCountMode.Fixed) return fixedCount;
        return Random.Range(randomMinCount, randomMaxCount + 1);
    }
    private void CacheBottomOffset()
    {
        Renderer[] renderers = prefabToSpawn.GetComponentsInChildren<Renderer>();
        float lowestY = float.MaxValue;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].bounds.min.y < lowestY)
                lowestY = renderers[i].bounds.min.y;
        }
        _bottomOffset = prefabToSpawn.transform.position.y - lowestY;
    }
}
