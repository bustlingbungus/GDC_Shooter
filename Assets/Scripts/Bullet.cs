using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 4f;

    float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = lifetime;   
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Destroy(gameObject);
        }
    }


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Enemy escript = collision.gameObject.GetComponent<Enemy>();
            escript.hitpoints--;

            Destroy(gameObject);
        }
    }
}
