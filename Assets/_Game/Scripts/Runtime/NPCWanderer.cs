using UnityEngine;

public class NPCWanderer : MonoBehaviour
{
    public float speed = 1.5f;
    public float turnSpeed = 3f;
    public float roamRadius = 12f;

    Vector3 home;
    Vector3 destination;

    void Start()
    {
        home = transform.position;
        PickDestination();
    }

    void Update()
    {
        Vector3 flat = destination - transform.position;
        flat.y = 0f;

        if (flat.magnitude < 1f)
        {
            PickDestination();
            return;
        }

        Vector3 dir = flat.normalized;
        transform.position += dir * speed * Time.deltaTime;

        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
    }

    void PickDestination()
    {
        Vector2 p = Random.insideUnitCircle * roamRadius;
        destination = home + new Vector3(p.x, 0f, p.y);
    }
}
