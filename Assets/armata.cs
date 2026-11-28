using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class armata : MonoBehaviour
{
    public GameObject pocisk;
    public Transform spawnPoint;
    public float shootForce;
    Vector2 shootDir;
    public Transform armataDirSample;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            shootForce += Time.deltaTime;

        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            GameObject blt = Instantiate(pocisk,spawnPoint.position, spawnPoint.rotation);
            if(shootForce < 4)
            {
                blt.GetComponent<Rigidbody2D>().AddForce(shootDir * 300 * shootForce, ForceMode2D.Force);
            }
            else
            {
                blt.GetComponent<Rigidbody2D>().AddForce(shootDir * 300 * 4, ForceMode2D.Force);
            }
                shootForce = 0;

        }
        shootDir = spawnPoint.position - this.transform.position;
        Debug.DrawRay(this.transform.position, shootDir);
        float input = Input.GetAxis("Vertical");
        transform.Rotate(0,0,15 * input * Time.deltaTime);

        fill.color = gradient.Evaluate();
    }
}
