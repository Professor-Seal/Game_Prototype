using System.Collections;
using UnityEngine;

public class Button_Behaviour : MonoBehaviour
{
    [SerializeField] Door_Behavoiur _doorBehavoiur;
    [SerializeField] bool _isDoorOpenButton;
    [SerializeField] bool _isDoorClosedButton;

    float _buttonSizeY;
    Vector3 _buttonUpPos;
    Vector3 _buttonDownPos;
    float _buttonDelay = 0.2f;
    bool _isPressingButton = false;
    public GameObject _door;

    private void Awake()
    {
        _buttonSizeY = transform.localScale.y / 2;
        _buttonUpPos = transform.position;
        _buttonDownPos = new Vector3(transform.position.x, transform.position.y - _buttonSizeY, transform.position.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            _isPressingButton = !_isPressingButton;

            if (_isDoorOpenButton && !_doorBehavoiur._isDoorOpen)
            {

                _doorBehavoiur._isDoorOpen = !_doorBehavoiur._isDoorOpen;
            }
            if (_isDoorClosedButton && _doorBehavoiur._isDoorOpen)
            {
                _doorBehavoiur._isDoorOpen = !_doorBehavoiur._isDoorOpen;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            StartCoroutine(ButtonUpDelay(_buttonDelay));
        }
    }

    IEnumerator ButtonUpDelay(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        _isPressingButton = false;
    }
}
