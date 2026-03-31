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
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Debug.Log("Colpito: " + hit.transform.name);
        }
    }
}
