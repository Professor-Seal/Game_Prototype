using UnityEngine;

public class Projectile_Behavoiur : MonoBehaviour
{
    public float speed;
    public float freezeTime;

    [SerializeField] private LayerMask Enemy;

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right * Time.deltaTime * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        Enemy_Movement enemy = other.GetComponent<Enemy_Movement>();
        if (enemy && gameObject.CompareTag("IceProjectile"))
        {
            Destroy(gameObject);
            enemy.Freeze(freezeTime);
        }

        if (enemy && gameObject.CompareTag("FireProjectile"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
