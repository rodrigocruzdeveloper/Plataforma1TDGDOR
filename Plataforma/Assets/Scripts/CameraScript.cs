using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float speed;
    [SerializeField] float leftLimit, rightLimit;   

    void Update()
    {
        Vector3 p = new Vector3(target.position.x, transform.position.y, transform.position.z);

        if(target.transform.position.x > leftLimit  && target.transform.position.x < rightLimit)
        {
            transform.position = Vector3.Lerp(transform.position, p, speed * Time.deltaTime);
        }        
    }
}
