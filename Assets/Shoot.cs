using UnityEngine;
using System.Collections;

public class Shoot : MonoBehaviour
{
    public Transform gunPoint;
    public float range = 100f;

    public GameObject hit1;
    public GameObject hit2;

    public ParticleSystem muzzleFlash;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ShootRay();
        }
    }

    void ShootRay()
    {
        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (Physics.Raycast(gunPoint.position, gunPoint.forward, out RaycastHit hit, range))
        {
            Debug.Log("Colpito: " + hit.collider.name);

            StopAllCoroutines();
            StartCoroutine(ShowHitMarker());
        }
    }

    IEnumerator ShowHitMarker()
    {
        hit1.SetActive(true);
        hit2.SetActive(true);

        yield return new WaitForSeconds(0.1f);

        hit1.SetActive(false);
        hit2.SetActive(false);
    }
}