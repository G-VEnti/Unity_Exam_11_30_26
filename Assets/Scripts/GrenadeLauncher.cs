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
            Instantiate(grenade, transform.position, transform.rotation);
            grenade.GetComponent<Rigidbody>().AddForce(transform.forward * force);
            grenade.GetComponent<Rigidbody>().AddTorque(new Vector3(Random.Range(min, max), Random.Range(min, max), Random.Range(min, max)), ForceMode.Impulse);
            exploding = true;

            if (exploding)
            {
                StartCoroutine(GrenadeExplosion());
            }
        }
    }

    IEnumerator GrenadeExplosion()
    {
        exploding = false;
        yield return new WaitForSeconds(3f);
        Instantiate(explosion, transform.position, transform.rotation);
        Destroy(grenade);
    }
}
