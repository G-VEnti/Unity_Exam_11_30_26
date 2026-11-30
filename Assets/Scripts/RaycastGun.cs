using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGun : MonoBehaviour
{
    public LineRenderer line;
    public float lineFadeSpeed;
    public LayerMask mask;
    public float knockbackForce = 10;

    private RaycastHit hit;
    void Update()
    {
        line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, line.startColor.a - Time.deltaTime * lineFadeSpeed);
        line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, line.endColor.a - Time.deltaTime * lineFadeSpeed);

        if (InputManager.input.Player.Attack.WasPressedThisFrame())
        {
            line.startColor = new Color(line.startColor.r, line.startColor.g, line.startColor.b, 1);
            line.endColor = new Color(line.endColor.r, line.endColor.g, line.endColor.b, 1);

            line.SetPosition(0, transform.position);
            line.SetPosition(1, transform.position + transform.forward * 1000);

            Debug.DrawRay(transform.position, transform.forward, Color.red);

            if (Physics.Raycast(transform.position, transform.forward, out hit, 1000))
            {
                if (hit.collider.gameObject.tag == "Enemy")
                {
                    hit.collider.gameObject.GetComponent<EnemyController>().Kill();
                }

                if (hit.collider.gameObject.GetComponent<Rigidbody>() != null)
                {
                    hit.collider.gameObject.GetComponent<Rigidbody>().AddForce(hit.point * knockbackForce);
                }

                line.SetPosition(1, hit.point);
            }
        }
    }
}
