using UnityEngine;

public class RandomJarSpawner : MonoBehaviour
{
    [SerializeField] private DragDropSystem[] _jars;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _maxTime;
    [SerializeField] private float _leftBoundary;
    [SerializeField] private float _rightBoundary;

    private float _timer;

    void Start()
    {
        _timer = _maxTime;
    }


    void Update()
    {
        if (_timer > 0) _timer -= Time.deltaTime;

        if (_timer <= 0)
        {
            Spawn();
            _timer = _maxTime;
        }
    }

    private void Spawn()
    {
        int index = Random.Range(0, _jars.Length);

        if (index < 0 || index > _jars.Length) return;

        DragDropSystem newJar = Instantiate(_jars[index], _spawnPoint.position, Quaternion.identity);
        newJar.transform.position = new Vector2(Random.Range((int)_leftBoundary, (int)_rightBoundary), _spawnPoint.position.y);
    }
}
