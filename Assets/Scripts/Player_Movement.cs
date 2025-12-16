using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    public float speed;
    private Rigidbody rb;

    public float jumpForce;
    public LayerMask groundLayer;
    public BoxCollider groundCollider;
    public bool OnGround;
    public bool doubleJump;

    [SerializeField] Renderer myRenderer;
    Material material;
    Color color;
    public float pickUpTimer;

    public Projectile_Behavoiur iceProjectilePrefab;
    public Projectile_Behavoiur fireProjectilePrefab;
    public Transform projectileSpawn;

    public bool canFireIce = false;
    public bool canFireFire = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        material = myRenderer.material;
        color = material.color;
    }

    public void Pickup(Color pickupColor)
    {
        material.color = pickupColor;
        Invoke("RestoreColor", pickUpTimer);
    }

    public void RestoreColor()
    {
        material.color = color;
        canFireIce = false;
        canFireFire = false;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 move = Vector3.right * Input.GetAxis("Horizontal");
        transform.Translate(move * speed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (OnGround)
            {
                OnGround = false;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (doubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                doubleJump = false;
            }
        }

        if (canFireIce && Input.GetButtonDown("Fire1"))
        {
            Instantiate(iceProjectilePrefab, projectileSpawn.position, transform.rotation);
        }

        if (canFireFire && Input.GetButtonDown("Fire2"))
        {
            Instantiate(fireProjectilePrefab, projectileSpawn.position, transform.rotation);
        }
    }

    public void OnCollisionEnter(Collision other)
    {
        if (groundLayer == (1 << other.gameObject.layer))
        {
            OnGround = true;
            doubleJump = true;
        }
    }
}
