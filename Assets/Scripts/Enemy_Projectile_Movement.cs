using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy_Projectile_Movement : MonoBehaviour
{
    private GameObject player;
    private Rigidbody rb;
    public LayerMask playerLayer;
    public float projectileSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player");

        Vector3 direction = player.transform.position - transform.position;
        rb.linearVelocity = new Vector2(projectileSpeed, 0);
    }


    public void OnCollisionEnter(Collision other)
    {
        Debug.Log("Collision");
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(player);
            Destroy(gameObject);
            RestartCurrentScene();
        }

        if (other.gameObject.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }

    public void RestartCurrentScene()
    {
        // Get the name of the current active scene
        string sceneName = SceneManager.GetActiveScene().name;

        // Load the scene with the same name
        SceneManager.LoadScene(sceneName);
    }
}
