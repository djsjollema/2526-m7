using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] GameObject Propellor;
    float speed = 3f;
    float getHorizontal;
    float getVertical;

    void Start()
    {
        
    }

    void Update()
    {

        getHorizontal = Input.GetAxis("Horizontal");
        getVertical = Input.GetAxis("Vertical");

        transform.Rotate(0, getHorizontal, 0);
        transform.Translate(Vector3.forward * Time.deltaTime * getVertical * speed);
    }

    private void FixedUpdate()
    {
        Propellor.transform.Rotate(0, 0, 15);
    }
}
