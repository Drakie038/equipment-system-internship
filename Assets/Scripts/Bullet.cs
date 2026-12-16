using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed;
    public GameObject Gun;

    private float bulletLifetime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Gun = FindAnyObjectByType<GunLogic>().gameObject;

        transform.rotation = Gun.transform.rotation;

        bulletLifetime = 3;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * Speed * Time.deltaTime;

        bulletLifetime -= Time.deltaTime;

        if (bulletLifetime <= 0 )
        {
            Destroy(gameObject);
        }
    }
}
