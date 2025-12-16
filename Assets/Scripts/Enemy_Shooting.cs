using UnityEngine;

public class Enemy_Shooting : MonoBehaviour
{
    public float timer;
    public float projectileTime;
    public GameObject projectile;
    public Transform spawnPoint;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer > projectileTime)
        {
            timer = 0;
            shootAtPlayer();
        }
    }
    void shootAtPlayer()
    {
        Debug.Log("Shoot");
        GameObject projectileObj = Instantiate(projectile, spawnPoint.transform.position, spawnPoint.transform.rotation) as GameObject;
        Rigidbody projectileRig = projectileObj.GetComponent<Rigidbody>();
        Destroy(projectileObj, 2f);
    }
}
