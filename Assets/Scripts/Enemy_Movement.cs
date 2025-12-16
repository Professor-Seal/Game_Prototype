using UnityEngine;

public class Enemy_Movement : MonoBehaviour
{
    public GameObject pointA;
    public GameObject pointB;
    public Rigidbody rb;
    private Transform currentPoint;
    public float enemySpeed;
    float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentPoint = pointB.transform;
        speed = enemySpeed;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;
        if (currentPoint == pointB.transform)
        {
            rb.linearVelocity = new Vector2(speed, 0);
        }
        else
        {
            rb.linearVelocity = new Vector2(-speed, 0);
        }

        Debug.Log($"{name} Distance = {Vector2.Distance(transform.position, currentPoint.position)}", gameObject);
        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointB.transform)
        {
            currentPoint = pointA.transform;
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointA.transform)
        {
            currentPoint = pointB.transform;
        }
    }

    internal void Freeze(float freezeTime)
    {
        speed = 0;
        Invoke("Thaw", freezeTime);
    }

    void Thaw()
    {
        speed = enemySpeed;
    }
}
