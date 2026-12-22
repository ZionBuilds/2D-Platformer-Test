using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    public Vector3 projectileMove;
    public float xMove;
    public float projectileTimer;

    public GMscript gm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       gm = GameObject.FindAnyObjectByType<GMscript>(); 
    }

    // Update is called once per frame
    void Update()
    {
      projectileMove = new Vector3(xMove,0);
      GetComponent<Transform>().position += projectileMove;

      projectileTimer += Time.deltaTime;
      
      if(projectileTimer > 1f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            gm.score += 1;
            if(gm.score != 4)
            {
                gm.ActionLog();
            }
            
            
        }
    }
}
