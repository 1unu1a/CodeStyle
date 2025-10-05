using UnityEngine;

public class GoPlaces : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private Transform pathRoot;

    private Transform[] _waypoints;
    private int _currentIndex;

    private void Start()
    {
        if (pathRoot == null)
        {
            Debug.LogError($"{nameof(GoPlaces)}: No path assigned");
            return;
        }

        _waypoints = new Transform[pathRoot.childCount];
        for (int i = 0; i < pathRoot.childCount; i++)
        {
            _waypoints[i] = pathRoot.GetChild(i);
        }

        SetNextDestination();
    }

    private void Update()
    {
        if (_waypoints == null || _waypoints.Length == 0)
        {
            return;
        }

        Transform target = _waypoints[_currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.001f)
        {
            SetNextDestination();
        }
    }

    private void SetNextDestination()
    {
        _currentIndex = (_currentIndex + 1) % _waypoints.Length;
        Vector3 nextPosition = _waypoints[_currentIndex].position;
        transform.forward = (nextPosition - transform.position).normalized;
    }
}