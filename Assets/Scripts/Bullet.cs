using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed;
    public GameObject Gun;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Gun = FindAnyObjectByType<GunLogic>().gameObject;

        transform.rotation = Gun.transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.forward * Speed * Time.deltaTime;
    }
}
