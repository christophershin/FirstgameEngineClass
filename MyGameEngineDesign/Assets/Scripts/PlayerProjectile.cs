using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{

    float lifetime = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        lifetime -= Time.deltaTime;

        if (lifetime >= 0)
        {
            transform.position += new Vector3(0, 60, 0) * Time.deltaTime;
        }
        else
        {
            Destroy(this.gameObject);
        }

    }



    
}
