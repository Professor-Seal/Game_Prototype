using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Player_Movement player = other.GetComponent<Player_Movement>();
        if (player)
        {
            ActivatePowerUp(player);
        }
    }

    public void ActivatePowerUp(Player_Movement player)
    {
        Debug.Log("Pickup worked!");

        if (CompareTag("IcePower"))
        {
            player.Pickup(Color.blue);
            Debug.Log("IcePower");
            ActivateFireIce(player);
            Debug.Log("FireIce");
        }

        if (CompareTag("FirePower"))
        {
            player.Pickup(Color.red);
            Debug.Log("FirePower");
            ActivateFireFire(player);
            Debug.Log("FireFire");
        }

        Destroy(gameObject);
    }

    public void ActivateFireIce(Player_Movement player)
    {
        player.canFireIce = true;
        player.canFireFire = false;
    }
    public void ActivateFireFire(Player_Movement player)
    {
        player.canFireFire = true;
        player.canFireIce = false;
    }
}
