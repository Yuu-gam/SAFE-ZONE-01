using UnityEngine;

public class BugAnimation : MonoBehaviour
{
    [SerializeField] private float maxAngle = 5f;
    [SerializeField] private float speed = 30f;

    private void Update()
    {
        Vector3 euler = transform.localEulerAngles;
        euler.y = Mathf.Sin(Time.time * speed) * maxAngle;
        transform.localEulerAngles = euler;
    }
}
