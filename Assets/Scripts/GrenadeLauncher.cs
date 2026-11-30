using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeLauncher : MonoBehaviour
{
    public GameObject grenade;
    public GameObject explosion;
    public float force = 5f;
    public float min = 0f;
    public float max = 10f;
    public bool exploding = false;


    void Update()
    {
        if (InputManager.input.Player.Interact.WasPressedThisFrame())
        {
            GameObject currentGrenade = Instantiate(grenade, transform.position, transform.rotation);
            currentGrenade.GetComponent<Rigidbody>().AddForce(transform.forward * force, ForceMode.Impulse);
            currentGrenade.GetComponent<Rigidbody>().AddTorque(new Vector3(Random.Range(min, max), Random.Range(min, max), Random.Range(min, max)), ForceMode.Impulse);
            exploding = true;

            if (exploding == true)
            {
                StartCoroutine(GrenadeExplosion(currentGrenade));
            }
        }
    }

    IEnumerator GrenadeExplosion(GameObject currentGrenade)
    {
        exploding = false;
        yield return new WaitForSeconds(3f);
        Instantiate(explosion, currentGrenade.transform.position, currentGrenade.transform.rotation);
        Collider[] hitColliders = Physics.OverlapSphere(currentGrenade.transform.position, 2.5f);
        foreach (var item in hitColliders)
        {
            if (item.tag == "Enemy")
            {
                item.GetComponent<EnemyController>().Kill();
            }

            if (item.GetComponent<Rigidbody>() != null)
            {
               item.GetComponent<Rigidbody>().AddForce(new Vector3(1,1,1) * force, ForceMode.Impulse);
            }
        }
        Destroy(currentGrenade);
    }
}
