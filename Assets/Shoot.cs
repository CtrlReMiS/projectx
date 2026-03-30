using UnityEngine;

public class Shoot : MonoBehaviour
{
    public float range = 100f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ShootRay();
        }
    }

    void ShootRay()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, range))
        {
            Debug.Log("Colpito: " + hit.transform.name);
        }
    }
}