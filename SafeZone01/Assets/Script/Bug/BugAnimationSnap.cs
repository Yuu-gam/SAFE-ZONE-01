using UnityEngine;

public class BugAnimationSnap : MonoBehaviour
{
    [SerializeField] private float minAngle = 0f;
    [SerializeField] private float maxAngle = 180f;
    [SerializeField] private float interval = 1f;

    private float timer;
    private bool isTrans = false;

    void Update()
    {
        timer += Time.deltaTime;
        isTrans = !isTrans;

        if(timer >= interval)
        {
            Vector3 euler = transform.localEulerAngles;
            euler.y = isTrans ? maxAngle : minAngle;
            transform.localEulerAngles = euler;
        }
    }
}
