using UnityEngine;

public class SpawnerCrystals : ResourceSpawner<Crystal>
{
    [SerializeField] private PlaceIntersector _placeIntersector;
    [SerializeField] private CrystalsPool _crystalsPool;
    [SerializeField] private float _startTime;
    [SerializeField] private float _repeatRate;
    [SerializeField] private float _minCentralPointSpawnAreaRadius;
    [SerializeField] private float _maxCentralPointSpawnAreaRadius;
    [SerializeField] private float _minSpawnAreaRadius;
    [SerializeField] private float _maxSpawnAreaRadius;
    [SerializeField] private int _minNumberCrystal;
    [SerializeField] private int _maxNumberCrystal;
    [SerializeField] private float _SpawnPositionYOffset;

    private Vector3 _intersectionPoin;
    private Vector3 _centralPointSpawn;

    private void Start()
    {
        InvokeRepeating(nameof(Spawn), _startTime, _repeatRate);
    }

    protected override void Release(Crystal crystal)
    {
        Unsubscribe(crystal);
        _crystalsPool.Release(crystal);
    }

    protected override void Subscribe(Crystal crystal)
    {
        crystal.Discarded += Release;
    }

    protected override void Unsubscribe(Crystal crystal)
    {
        crystal.Discarded -= Release;
    }

    private void Spawn()
    {
        _centralPointSpawn = GetRandomOriginPoint(_minCentralPointSpawnAreaRadius, _maxCentralPointSpawnAreaRadius, transform.position);
        int numberCrystals = Random.Range(_minNumberCrystal, _maxNumberCrystal);

        for (int i = 0; i < numberCrystals; i++)
        {
            Crystal crystal = _crystalsPool.Get();
            crystal.Initialize();
            Subscribe(crystal);
            _placeIntersector.AssignIntersectionPointPosition(GetRandomOriginPoint(_minSpawnAreaRadius, _maxSpawnAreaRadius, _centralPointSpawn));
            _intersectionPoin = _placeIntersector.IntersectionPoin;
            _intersectionPoin.y += _SpawnPositionYOffset;
            AssignObjectPosition(crystal, _intersectionPoin);
        }
    }

    private Vector3 GetRandomOriginPoint(float minRadius, float maxRadius, Vector3 centerPoint)
    {
        float randomRadius = Random.Range(minRadius, maxRadius);
        Vector3 randomPoint = Random.insideUnitCircle.normalized * randomRadius;
        randomPoint.x += centerPoint.x;
        randomPoint.z = randomPoint.y + centerPoint.z;
        randomPoint.y = 0;
        return randomPoint;
    }
}