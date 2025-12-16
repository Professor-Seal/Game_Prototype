using UnityEngine;

public class Door_Behavoiur : MonoBehaviour
{
    public bool _isDoorOpen = false;
    public Vector3 _doorClosedPos;
    public Vector3 _doorOpenPos;
    float _doorSpeed = 10f;

    public void Awake()
    {
        _doorClosedPos = transform.position;
        _doorOpenPos = new Vector3(transform.position.x, transform.position.y + 3f, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {

        if (_isDoorOpen)
        {
            OpenDoor();
        }

        else
        {
            CloseDoor();
        }
    }

    public void OpenDoor()
    {
        Debug.Log("DoorOpen");

        if (transform.position != _doorOpenPos)
        {
            transform.position = Vector3.MoveTowards(transform.position, _doorOpenPos, _doorSpeed * Time.deltaTime);
        }
    }

    public void CloseDoor()
    {
        if (transform.position != _doorClosedPos)
        {
            transform.position = Vector3.MoveTowards(transform.position, _doorClosedPos, _doorSpeed * Time.deltaTime);
        }
    }
}
