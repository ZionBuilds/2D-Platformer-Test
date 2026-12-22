using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class PlayerMovementScript : MonoBehaviour
{
    private Animator animator;
    public InputActionAsset inputActions;
    public InputAction move;
    
    public int health = 3;
    public GameObject player;
    public GameObject gameManager;
    public InputAction jump;
    public GameObject projectile;
    public GameObject rightSpawn;
    public GameObject leftSpawn;
    public int playerFacing;
    public int maxJump = 2;
    public int jumpRemaining;
    public GMscript gm;

    public InputAction attack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private Vector2 moveAmt;
    public Vector2 jumpAmt;

    public bool canJump = false;

    public bool isGrounded = true;
    public float speed;

    private Rigidbody2D rigidBody;

    public void Awake()
    {
        move = inputActions.FindAction("Move");
        jump = inputActions.FindAction("Jump");
        attack = inputActions.FindAction("Attack");
    }
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        gm = GameObject.FindAnyObjectByType<GMscript>();
        animator = GetComponent<Animator>();
        canJump = false;

        
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetFloat("Speed", Mathf.Abs(moveAmt.magnitude * speed));
        

        if(canJump == false && jump.WasPressedThisFrame())
        {
            canJump = true;
            isGrounded = false;
            animator.SetBool("CanJump", true);
            
        }

        //if(jumpRemaining > 0 && jump.WasPressedThisFrame())
        //{
           // rigidBody.AddForce(jumpAmt);

            
        //}


        //{
           // animator.SetBool("Jump", canJump) = true;
        //}

        // we have to make where the player is in the air when he pressed the jump trigger 
        
       
        
        
        // if they press the the jump then they will jump
        
        moveAmt = move.ReadValue<Vector2>();
        rigidBody.AddForce(moveAmt * speed);

        bool flipped = moveAmt.x < 0;
        this.transform.rotation = Quaternion.Euler(new Vector3(0f, flipped ? 180f: 0f, 0f)); 

        if(canJump == true)
        {
            if(jump.WasPressedThisFrame())
            {
                canJump = false;
                rigidBody.AddForce(jumpAmt);
            }
        }

        if(move.ReadValue<Vector2>().x < 0)
        {
            playerFacing = -1;
        }

        if(move.ReadValue<Vector2>().x > 0)
        {
            playerFacing = 1;
        }

        if(attack.WasPressedThisFrame())
        {
            FireProjectiles(playerFacing);
        }
    }

    private void OnLand()
    {
        isGrounded = true;
        canJump = false;
        animator.SetBool("CanJump",false);
    }

    private void FixedUpdate()
    {
        if(moveAmt != Vector2.zero)//(0,0)
        {
            var xMovement = moveAmt.x * speed * Time.deltaTime;
            this.transform.Translate(new Vector3(xMovement, 0), Space.World);
        }
    }

    void FireProjectiles(int dir)
    {
        if(dir == 1)
        {
            projectile.GetComponent<ProjectileScript>().xMove = .15f;
            Instantiate(projectile,rightSpawn.GetComponent<Transform>().position, Quaternion.identity);
        }

        if(dir == -1)
        {
            projectile.GetComponent<ProjectileScript>().xMove = -.15f;
            Instantiate(projectile,leftSpawn.GetComponent<Transform>().position, Quaternion.identity);

        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if(collision.gameObject.tag == "Platform")
        {
            OnLand();
            
        }

        if(collision.gameObject.tag == "Enemy")
        {
            if(health > 0)
            {
                //
                health -= 1;

            }

            else if(health <= 0)
            {
                gm.ActionLog(false);
                //Destroy(gameObject);
                Destroy(player.gameObject); 
            }
        
                 
        
        }  

        if(collision.gameObject.tag == "Coin")
        {
            gameManager.GetComponent<GMscript>().score += 1;
            Destroy(collision.gameObject);
           
        }
        
    }
}
