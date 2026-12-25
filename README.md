# 2D Platformer Test
### Unity · C# · 2D Game Development · Gameplay Programming

<p align="center">
  <strong>A hands-on Unity development project focused on building gameplay systems, implementing C# mechanics, configuring animations, and developing a functional 2D platformer.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Engine-Unity-black?style=for-the-badge&logo=unity" />
  <img src="https://img.shields.io/badge/Language-C%23-68217A?style=for-the-badge&logo=csharp" />
  <img src="https://img.shields.io/badge/Development-2D%20Platformer-blue?style=for-the-badge" />
  <img src="https://img.shields.io/badge/Project-Type%3A%20Coursework-orange?style=for-the-badge" />
</p>

---

#  Table of Contents

| Section | Description |
|---|---|
| [01. Project Overview](#-01-project-overview) | Introduction and project objectives |
| [02. Development Goals](#-02-development-goals) | Skills and systems explored |
| [03. Gameplay Features](#-03-gameplay-features) | Implemented gameplay mechanics |
| [04. Player Movement](#-04-player-movement) | Movement and running |
| [05. Jumping System](#-05-jumping-system) | Player jumping mechanics |
| [06. Shooting System](#-06-shooting-system) | Projectile-based gameplay |
| [07. Collectibles and Scoring](#-07-collectibles-and-scoring) | Coins and score tracking |
| [08. Health System](#-08-player-health-system) | Player health and damage |
| [09. Enemy Interactions](#-09-enemy-interactions) | Collision and enemy encounters |
| [10. Game States](#-10-game-states-and-objectives) | Win and lose conditions |
| [11. User Interface](#-11-user-interface-and-canvas) | In-game UI |
| [12. Sprite Sheets and Animation](#-12-sprite-sheets-and-animation) | Sprite slicing and animation clips |
| [13. Animator Controller](#-13-animator-controller-and-state-machine) | Animation states and transitions |
| [14. C# Code Documentation](#-14-c-code-documentation) | Source-code evidence |
| [15. Development Process](#-15-development-process) | Implementation and testing |
| [16. Challenges and Refinements](#-16-challenges-and-refinements) | Issues and improvements |
| [17. Technical Skills](#-17-technical-skills-developed) | Concepts practiced |
| [18. Project Status](#-18-project-status) | Current implementation status |
| [19. Future Improvements](#-19-future-improvements) | Planned refinements |
| [20. Reflection](#-20-final-reflection) | What I learned |

---

#  01. Project Overview

The **2D Platformer Test** is a Unity-based game development project created using C#.

The project involved implementing several interconnected gameplay systems, including player movement, jumping, shooting, collectible objects, scoring, player health, enemy interactions, and game-state management.

Beyond implementing individual mechanics, the project required connecting different systems so that they could work together as part of one playable experience.

For example, collecting coins contributes to the player's score, while defeating enemies contributes toward the overall completion objective. The player also has a limited amount of health, and losing all available health triggers a game-over state.

The project also involved working with Unity's animation workflow. I sliced a sprite sheet into individual sprites, created animation clips, and configured an Animator Controller to connect animations with gameplay actions.

This project provided practical experience working with Unity's 2D development environment and C# scripting while completing a structured development assignment under a limited timeframe.

<details>
<summary><strong>Project Preview — Add Gameplay Screenshots</strong></summary>

| Screenshot | Description |
|---|---|
| `images/gameplay.png` | Main gameplay view |
| `images/player.png` | Player character |
| `images/enemies.png` | Enemy interactions |
| `images/coins.png` | Collectible objects |
| `images/game-over.png` | Lose-state UI |
| `images/animation.png` | Player animation |

</details>

---

#  02. Development Goals

The purpose of this project was to practice building a 2D game through a combination of programming, Unity editor configuration, animation development, and gameplay testing.

The main development goals included:

| Development Area | Objective |
|---|---|
| Player Controls | Implement responsive player movement |
| Jumping | Allow the player to jump during gameplay |
| Shooting | Implement a projectile-based attack |
| Collectibles | Create collectible coins |
| Scoring | Track the player's collection progress |
| Health | Give the player a limited health supply |
| Enemy Interactions | Implement enemy-related gameplay interactions |
| Game Management | Connect gameplay outcomes to win and lose states |
| Animation | Create running and jumping animations |
| UI | Display game-state information through a Canvas |

<img width="1172" height="907" alt="Screenshot 2026-12-21 102813" src="https://github.com/user-attachments/assets/2e6470c8-cc78-4be7-a37d-6e872854c561" />


### Core Development Focus

The project brought together three major areas of development:

<details>
<summary><strong> Gameplay Programming</strong></summary>

Implementing the mechanics that control the player's interactions with the game world.

- Movement
- Jumping
- Shooting
- Collectibles
- Scoring
- Health
- Enemy interactions

</details>

<details>
<summary><strong> Animation and Visual Development</strong></summary>

Working with sprite assets and Unity's animation tools.

- Sprite-sheet slicing
- Creating animation clips
- Configuring an Animator Controller
- Connecting animation states to gameplay actions

</details>

<details>
<summary><strong> Game Systems and UI</strong></summary>

Connecting individual gameplay mechanics into a larger game structure.

- Player health management
- Enemy collision handling
- Win and lose conditions
- Canvas-based UI
- Gameplay objectives

</details>

---

#  03. Gameplay Features

The following table summarizes the mechanics implemented during development.

| Feature | Implementation | Status |
|---|---|---|
| Player Movement | C# player movement system | ✅ Implemented |
| Jumping | Player jump functionality | ✅ Implemented |
| Shooting | Projectile-based attack | ✅ Implemented |
| Running | Player running functionality | ✅ Implemented |
| Collectible Coins | Coin collection | ✅ Implemented |
| Score Tracking | Score increases through coin collection | ✅ Implemented |
| Player Health | Three health points | ✅ Implemented |
| Enemy Interactions | Enemy-player collision | ✅ Implemented |
| Game Over | Lose state after player defeat | ✅ Implemented |
| Win Objective | Collect all coins and destroy all enemies | ✅ Implemented |
| Running Animation | Sprite-based animation | ⚠️ Refinement needed |
| Jumping Animation | Sprite-based animation | ✅ Implemented |


---

# 04. Player Movement ( Without the Animation)

Player movement was one of the foundational systems developed for the platformer.

The player can move through the game environment and use the Input Action system allows movement to be functional across the level.
```csharp
public InputActionAssets inputActions;
//This allows us to pull directly from Unity New Input system. What we are doing is that we are declaring the file that stores our own input configuration in unity input system. `inputActions` is a reference to that file.
public InputAction move;
public InputAction jump
public InputAction attack;
```
Then: 
```chsharp
private void Awake()
{
    move = inputActions.FindAction("Move");
    jump = inputActions.FindAction("Jump");
    attack = inputActions.FindAction("Attack");
}
```

This retrieves individual actions we made from an Input Action Asset.
Separating the movement , `amt` , jumping, and attacking into distinct input actions.


This allows me to use Unity's newer Input System rather than relying exclusively on manually checking keyboard inputs with. Addtionally saying if you want cross compatablity, the older input system limits to one device inputs then for another.:

```csharp
public void()
{
  if(Input.GetKeydown(KeyCode.Space))
  {
    ///space was pressed
  }
}
```

The New one does not allow that because its able to translate whatever your on mouse and keyboard , controller or any device.

### Vector2 mathematics:


```csharp
public Vector2 jumpAmt
public Vector2 moveAmt;
```

This is particularly important because Unity's Vector2 shows only two-dimensional vectors which is the X and Y axis.
For example:
X: horizontal direction.
Y: vertical direction.

This is useful for:
Horizontal player movement.
Vertical jumping.
Directional movement.
And applying forces and velocity.

We can use Unity's existing mathematical structures instead of reinventing. 

> Important: We will reinvent a physics engine for our own custom Vectors, rigidbody since this will be in future development.

### Rigidbody2D integration

```csharp
private Rigidbody2D rigidBody;

void Start()
{
    rigidBody = GetComponent<Rigidbody2D>();
}
```

We need to get Rigidbody2D attached to the  player GameObject, which gives the script we made physics properties.


### Gameplay state management
```csharp
public bool canJump;//should the Player jump
public int playerFacing;//control directions
```

Variable Purpose: 
This variable `canJump` Boolean state was made to represent whether if jumping is allowed. 

The `playerFacing` Integer is also to represent the player's facing direction.

Like -1 and 1. 

The movement system also works alongside the character's animation setup, allowing the player's visual state to correspond with gameplay actions.

### Implemented Functionality

- Horizontal player movement.
- Running functionality.
- Player movement during gameplay.
- Integration with the player animation system.

### C# Implementation

**Relevant source file:** `[PlayerMovementScript.cs]`

```csharp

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

```

### Code Evidence

| Item | Documentation |
|---|---|
| Script | `[PlayerMovementScript.cs]` |
| Main Function | `[Movement and interactions]` |
| Input Handling | `[Input Actions & Vector]` |
| Movement Logic | `[Reads input actions (Move, Jump, Attack). The animator speed based on movement input. Detects jump press and sets animation flags]` |

### Video of Run Animation

https://github.com/user-attachments/assets/c0ddca6c-d370-4e46-807b-30c5fdf1bca5 

---

# 05. Jumping System

The jumping mechanic allows the player to move vertically through the game environment.

Jumping was implemented as a separate gameplay action and was also connected to the animation workflow.

This required coordinating the player's gameplay behavior with the character's visual presentation.

### Implemented Functionality

- Player jumping.
- Jump-related gameplay behavior.
- Jumping animation.
- Integration with the player's movement system.

### C# Implementation

**Relevant source file:** `[PlayerMovementScript.cs]`

```csharp
 public int maxJump = 2;
 public Vector2 jumpAmt;
 public InputAction jump;
 public void Awake()
    {
        move = inputActions.FindAction("Move");
    }
    private Rigidbody2D rigidBody;
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>()
        animator = GetComponent<Animator>();
        canJump = false;
    }

    void Update()
    {
        if(canJump == false && jump.WasPressedThisFrame())
        {
            canJump = true;
            isGrounded = false;
            animator.SetBool("CanJump", true);
            
        }

        if(canJump == true)
        {
            if(jump.WasPressedThisFrame())
            {
                canJump = false;
                rigidBody.AddForce(jumpAmt);
            }
        }       
    }

    private void OnLand()
    {
        isGrounded = true;
        canJump = false;
        animator.SetBool("CanJump",false);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if(collision.gameObject.tag == "Platform")
        {
            OnLand();
            
        }
```

### Code Evidence

| Item | Documentation |
|---|---|
| Script | `[PlayerMovementScript.cs]` |
| Jump Function | `[Allows them to Jump]` |
| Input Handling | `[Input Actions , Bools , Animation, Ground detection]` |
| Physics Interaction | `[RigidBody , Vectors]` |
| Animation Connection | `[Use Animators to connect the Jump animation , and also programmed it in c#]` |

### Screenshot

https://github.com/user-attachments/assets/949dd744-1e63-4cf0-9f5f-4d4ad962becc 

---

# 06. Shooting System

The platformer also includes a shooting mechanic.

This feature allows the player to use a projectile-based attack as part of the gameplay experience.

## Player Shooting Animation

> This project focuses on developing and implementing player shooting animations in Unity.

#### Current Development Status

I am currently working on the player's shooting animation system, including:

- Shooting while idle.
- Shooting while running.
- Additional shooting animation states planned for future development.

> Development Notes

> This section is currently under development. Additional visual references, gameplay footage, and implementation details will be added as development progresses.

Status: Work in Progress

For the  implementation of Shooting itself involves how the shooting action is triggered and how projectiles interact with the game environment.

### Implemented Functionality

- Player shooting.
- Projectile-based gameplay.
- Shooting functionality integrated into the player experience.

### C# Implementation

**Relevant source file:** `[PlayerMovementScript.cs]`

```csharp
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

```

### Projectile Implementation

**Relevant source file:** `[ProjectileScript.cs]`

```csharp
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
```

### Code Evidence

| Item | Documentation |
|---|---|
| Shooting Script | `[PlayerMovementScript.cs]` |
| Projectile Script | `[ProjectileScript.cs]` |
| Shooting Function | `[Interacts with player movement and causes it to shoot]` |
| Projectile Creation | `[It Instantiates at the player direction , and moves ]` |
| Projectile Behavior | `[It is called at the player position and moved but destroys if it is over 1 second. If interacted with enemy it will destroy it]` |

### Screenshot

![Shooting Mechanic](images/shooting-system.png)

---

#  07. Collectibles and Scoring

Collectible coins were implemented as part of the platformer's scoring system.

When the player collects coins, their score increases.

The collectible system also contributes to the overall game objective: the player must collect all available coins and destroy all enemies to complete the level.

### Implemented Functionality

- Collectible coin objects.
- Player interaction with collectible objects.
- Score increases after collecting coins.
- Collection progress contributes toward the win objective.

### C# Implementation

**Relevant source file:** `[Insert actual collectible script filename]`

```csharp

// Insert the actual coin collection code here.

```

### Score Management

**Relevant source file:** `[PlayerMovementScript.cs]`

```csharp

if(collision.gameObject.tag == "Coin")
{
    gameManager.GetComponent<GMscript>().score += 1;
    Destroy(collision.gameObject);     
}

```

### Gameplay Objective

<details>
<summary><strong> Level Completion Requirements</strong></summary>

The player must complete both objectives:

1. Collect all available coins.
2. Destroy all enemies.

Both requirements contribute to the overall win condition.

</details>

### Screenshot


---

# 08. Player Health System

A health system was implemented to give the player a limited amount of survivability during gameplay.

The player begins with **3 HP**.

If the player's health reaches zero, the player is destroyed and the GameManager triggers the lose state.

This introduces a consequence for gameplay interactions and makes the player's health an important part of the game loop.

### Health Configuration

| Property | Value |
|---|---|
| Starting Health | 3 HP |
| Maximum Health | 3 HP |
| Health Depletion | 0 HP |
| Result | Player is destroyed |
| Game Outcome | You Lose state |

### C# Implementation

**Relevant source file:** `[GMscript.cs]`
```csharp

using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class GMscript : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI actionText;
    public List<string> events;
    private bool endGame = false;

    void Update()
    {
        if(score == 5 && !endGame)
        {
            endGame = true;
            ActionLog(true);
            Application.Quit();
        }
    }

    public void ActionLog(bool won)
    {
        actionText.text = "";

        if(won == true)
        {
            events.Add("The player won! Their score is" + score + "\n");

        }

        else
        {
            events.Add("The player lost. Thier Score is" + score + "\n");

        }

        foreach(string s in events)
        {
            actionText.text += s;
        }
    }
    
}

```

### C# Implementation

**Relevant source file:** `[PlayerMovementScript.cs]`

```csharp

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

```


### Code Evidence

| Item | Documentation |
|---|---|
| Health Variable | `[health]` |
| Starting Health | `3` |
| Damage Function | `[ Causes health to be destroyed when hit]` |
| Health Check | `[ If health is over 0 then remove hp but if its to 0 then destroy the the player which is the game object itself]` |
| Player Destruction | `[Add TextMeshPro , Booleans and Destroying GameObjects]` |

### Screenshot

![Player Health](images/player-health.png)
<img width="460" height="952" alt="Screenshot 2026-12-22 103209" src="https://github.com/user-attachments/assets/28c738df-eb43-4d08-b539-072192e1d013" />


---

#  09. Enemy Interactions

Enemy interactions are another important part of the platformer's gameplay.

The player must interact with enemies as part of the level's completion objective.

Enemy encounters also have consequences for the player. When an enemy touches the player, the player is destroyed and the GameManager triggers the lose state.

This interaction connects the enemy collision system with the overall game-state management.

### Implemented Functionality

- Enemy-related gameplay.
- Player-enemy collision interaction.
- Player destruction following enemy contact.
- Lose-state activation through the GameManager.

### C# Implementation

**Relevant source file:** `[GMscript.cs]`

```csharp

    public void ActionLog()
    {
        actionText.text = "";
        events.Add("The player defeated an enemy! Their score is now" + score + "\n" + "\n");

        foreach(string s in events)
        {
            actionText.text += s;
        }
    }

```

### Enemy Destruction

**Relevant source file:** `[PlayerMovementScript.cs]`

```csharp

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

```

### Code Evidence

| Item | Documentation |
|---|---|
| Enemy Script | `[PlayerMovementScript.cs]` |
| Collision Function | `[I I collide with the tag with the enemy]` |
| Collision Condition | `[Verified implementation]` |
| Enemy Destruction | `[Verified implementation]` |
| GameManager Connection | `[Verified implementation]` |



---

# 10. Game States and Objectives

The project includes game-state handling through a GameManager.


The GameManager is responsible for triggering the lose state when the player is defeated.

The project also includes a level completion objective that requires the player to collect all coins and destroy all enemies.

UI Game states like win or lose conditions and other UI elements

### Win Condition

The player must satisfy both requirements:

| Objective | Requirement |
|---|---|
| Collectibles | Collect every coin |
| Enemies | Destroy every enemy |
| Overall Result | Complete both objectives to win |

### Lose Conditions

The player can lose through the following situations:

| Condition | Result |
|---|---|
| Player Health Reaches 0 | Player is destroyed |
| Enemy Touches Player | Player is destroyed |
| Player Defeated | GameManager triggers lose state |

### C# Implementation

**Relevant source file:** `[GMscript.cs]`

```csharp

using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class GMscript : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI actionText;
    public List<string> events;
    
    
    

    private bool endGame = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void Update()
    {
        if(score == 5 && !endGame)
        {
            endGame = true;
            ActionLog(true);
            Application.Quit();
        }
    }

   

    public void ActionLog()
    {
        actionText.text = "";
        events.Add("The player defeated an enemy! Their score is now" + score + "\n" + "\n");

        foreach(string s in events)
        {
            actionText.text += s;
        }
    }

    public void ActionLog(bool won)
    {
        actionText.text = "";

        if(won == true)
        {
            events.Add("The player won! Their score is" + score + "\n");

        }

        else
        {
            events.Add("The player lost. Thier Score is" + score + "\n");

        }

        foreach(string s in events)
        {
            actionText.text += s;
        }
    }

    // Update is called once per frame
    
}

```

### Win-State Implementation

```csharp

public void ActionLog(bool won)
    {
        actionText.text = "";

        if(won == true)
        {
            events.Add("The player won! Their score is" + score + "\n");

        }

        else
        {
            events.Add("The player lost. Thier Score is" + score + "\n");

        }

        foreach(string s in events)
        {
            actionText.text += s;
        }
    }

```

### Lose-State Implementation

```csharp

private bool endGame = false;
   
    void Update()
    {
        if(score == 5 && !endGame)
        {
            endGame = true;
            ActionLog(true);
            Application.Quit();
        }
    }

```

#  12. Sprite Sheets and Animation

One of the visual development tasks involved working with sprite sheets and creating animations for the player character.

Instead of treating every animation frame as an unrelated asset, I worked through Unity's sprite-sheet workflow.

The sprite sheet was sliced into individual sprites using Unity's Sprite Editor. Those individual sprites were then used to create animation clips.

### Development Workflow

```text
Sprite Sheet
     |
     v
Unity Sprite Editor
     |
     v
Slice Individual Sprites
     |
     v
Create Animation Clips
     |
     v
Configure Animator Controller
     |
     v
Connect Animations to Gameplay
```

### Animation Work

| Animation | Purpose | Status |
|---|---|---|
| Running | Represents the player's running movement |  Refinement needed ⚠️ |
| Jumping | Represents the player's jumping action | ✅ Implemented |

### Sprite Sheet Slicing

The sprite sheet was imported into Unity and sliced into individual sprite frames.

These frames provided the visual assets used to assemble the player's animation clips.


### Animation Clips

After slicing the sprites, animation clips were created using the individual frames.

**Screenshots:**

| Running Animation | Jumping Animation |
|---|---|
| ![Running Clip](images/running-animation.png) | ![Jumping Clip](images/jumping-animation.png) |

---

# 13. Animator Controller and State Machine

Unity's Animator Controller was used to organize the player's animation states.

The Animator Controller provides a visual state-machine structure for organizing animations and their transitions.

During development, I configured the animation system to support the player's running and jumping actions.

### Animation Development

The workflow involved:

1. Slicing the character sprite sheet.
2. Creating animation clips from the individual frames.
3. Setting up the Animator Controller.
4. Creating animation states.
5. Configuring transitions between states.
6. Connecting the animation setup to gameplay behavior.

### Animator Documentation

| Component | Description |
|---|---|
| Animator Controller | Organizes the player's animation states |
| Animation Clips | Contain the running and jumping animations |
| States | Represent the animations within the Animator |
| Transitions | Control movement between animation states |
| Parameters | `[Document actual parameters after inspection]` |

### Animator Screenshots
<img width="1861" height="730" alt="Screenshot 2026-12-24 7 23 55 PM" src="https://github.com/user-attachments/assets/6117665e-c41a-4a0d-bd56-c93e853d6fd1" />
> This is the Idle animations

![Animator <img width="1840" height="534" alt="Screenshot 2026-12-24 7 20 38 PM" src="https://github.com/user-attachments/assets/ee0f5022-5b18-471b-84fd-4b5de39af88c" />

This is the run animations 

**Important Note** : I do have the jump animation and currently implementing shooting idle animation and shooting running animation I don't have the pictures or video for it. 





### C# Animation Integration

If the project uses C# to update Animator parameters, document the relevant code below.

**Relevant source file:** `[Insert actual script filename]`

```csharp

// Insert the verified Animator parameter or animation code here.

```

### Current Animation Refinement

The running functionality works, but the running animation currently has a visual glitch.

The cause has not yet been confirmed. It may involve the animation clip, Animator Controller configuration, or the code connecting gameplay behavior to animation.

This remains an area for further testing and refinement.

---

#  14. C# Code Documentation

This section is dedicated to the actual source code used in the project.

The purpose is to connect each documented gameplay feature with its corresponding C# implementation.

Rather than presenting generic Unity examples, this documentation will use the actual scripts from the project.

**Code documentation standard:**

- Only include code verified from the project.
- Preserve the original implementation.
- Identify the script associated with each feature.
- Explain what the code demonstrates.
- Leave sections empty until the correct implementation is available.

# 14. C# Code Documentation

This section is dedicated to the actual source code used in the project.

The purpose is to connect each documented gameplay feature with its corresponding C# implementation.

Rather than presenting generic Unity examples, this documentation will use the actual scripts from the project.

**Code documentation standard:**

- Only include code verified from the project.
- Preserve the original implementation.
- Identify the script associated with each feature.
- Explain what the code demonstrates.
- Leave sections empty until the correct implementation is available.

## Source Code Evidence Table

| Gameplay Feature | Script Name | Code Added |
|---|---|---|
| Player Movement | `[Filename]` | ⬜ |
| Jumping | `[Filename]` | ⬜ |
| Shooting | `[Filename]` | ⬜ |
| Projectile Behavior | `[Filename]` | ⬜ |
| Coin Collection | `[Filename]` | ⬜ |
| Score Management | `[Filename]` | ⬜ |
| Player Health | `[Filename]` | ⬜ |
| Enemy Collision | `[Filename]` | ⬜ |
| Enemy Destruction | `[Filename]` | ⬜ |
| GameManager | `[Filename]` | ⬜ |
| Win Condition | `[Filename]` | ⬜ |
| Lose Condition | `[Filename]` | ⬜ |
| Animation Integration | `[Filename]` | ⬜ |
| UI Integration | `[Filename]` | ⬜ |

## Additional Script Documentation

Use this space for any additional scripts or mechanics discovered during the project review.

### Script 01 — `[Script Name]`

**Purpose:** `[Describe what the script controls.]`

```csharp

// Insert verified source code.

```

### Script 02 — `[Script Name]`

**Purpose:** `[Describe what the script controls.]`

```csharp

// Insert verified source code.

```

### Script 03 — `[Script Name]`

**Purpose:** `[Describe what the script controls.]`

```csharp

// Insert verified source code.

```

### Script 04 — `[Script Name]`

**Purpose:** `[Describe what the script controls.]`

```csharp

// Insert verified source code.

```

---

#  15. Development Process

Developing this platformer required working across several different parts of Unity.

The project was not limited to writing C# scripts. It also involved configuring objects in the Unity Editor, working with imported visual assets, setting up animation systems, and connecting different gameplay components.

### Development Stages

| Stage | Work Completed |
|---|---|
| 01 | Established the basic player gameplay |
| 02 | Implemented player movement and jumping |
| 03 | Added shooting functionality |
| 04 | Implemented collectible coins and scoring |
| 05 | Added player health |
| 06 | Connected enemy interactions to player defeat |
| 07 | Established win and lose objectives |
| 08 | Configured Canvas-based lose-state UI |
| 09 | Sliced sprite sheets and created animation clips |
| 10 | Configured the Animator Controller |
| 11 | Tested gameplay and identified animation refinements |

### Working Across Different Unity Systems

<details>
<summary><strong> C# Scripting</strong></summary>

C# was used to implement gameplay functionality and connect different mechanics.

The source-code documentation will show the actual scripts used for each feature.

</details>

<details>
<summary><strong> Unity Editor</strong></summary>

The Unity Editor was used to configure the project, organize gameplay objects, import assets, and set up the visual components of the game.

</details>

<details>
<summary><strong> Animation Tools</strong></summary>

The Sprite Editor, animation clips, and Animator Controller were used to build the player's animation workflow.

</details>

<details>
<summary><strong> Testing and Refinement</strong></summary>

Gameplay testing helped identify areas requiring further refinement, including the current running-animation issue.

</details>

---

#  16. Challenges and Refinements

Development also involved identifying issues and determining which parts of the project needed additional attention.

Rather than considering every implementation finished simply because the gameplay mechanic worked, I tracked visual and functional refinements separately

### Current Issues and Improvements

| Area | Observation | Next Step |
|---|---|---|
| Running Animation | Running works, but the animation has a glitch | Inspect the animation clip, Animator Controller, and code |
| Animation Integration | Needs further verification | Test the connection between gameplay and animation |
| Code Documentation | Actual scripts still need to be added | Review and document the source files |
| Gameplay Testing | Additional testing may reveal improvements | Test interactions and game-state behavior |

### Running Animation Investigation

One of the remaining tasks is resolving the running-animation glitch.

The running mechanic itself works, so the issue is currently being treated as an animation refinement rather than a failure of the movement system.

The next step is to inspect the animation clip, Animator transitions, and any relevant C# animation parameters to determine the cause.

**Planned investigation:**

- Review the running animation frames.
- Inspect the Animator Controller.
- Review animation transitions.
- Inspect the C# code responsible for animation updates.
- Test the animation during actual movement.

---

# 🧠 17. Technical Skills Developed

This project provided practical experience across several areas of game development.

| Category | Concepts Practiced |
|---|---|
| Programming | C# scripting |
| Gameplay | Player movement and jumping |
| Combat Mechanics | Shooting and projectiles |
| Game Objects | Collectibles and enemies |
| Scoring | Score tracking |
| Game Systems | Health and game-state management |
| Collision | Player-enemy interactions |
| UI | Unity Canvas |
| 2D Graphics | Sprite sheets and sprite slicing |
| Animation | Animation clips and Animator Controller |
| Testing | Identifying and refining gameplay issues |

### Key Takeaways

**1. Connecting Gameplay Systems**

Individual mechanics become more meaningful when they work together. Player health, enemy interactions, scoring, and game-state management all contribute to the overall gameplay experience.

**2. Working with Unity's Animation Pipeline**

Creating animations involves more than importing a sprite sheet. The process also requires slicing sprites, assembling animation clips, configuring states, and connecting those states to gameplay.

**3. Understanding the Relationship Between Code and the Editor**

Not every part of a Unity project is implemented entirely through C#. Some systems involve a combination of scripts, Inspector configuration, imported assets, and visual editor tools.

**4. Testing and Refinement**

A mechanic can function correctly while still requiring visual or technical improvements. The running-animation issue is an example of why testing needs to include both gameplay functionality and presentation.

---

# 📊 18. Project Status

The following table tracks the current state of the project based on the development work documented so far.

<details>
<summary><strong>View Development Checklist</strong></summary>

| Task | Status |
|---|---|
| Player Movement | ✅ |
| Jumping | ✅ |
| Shooting | ✅ |
| Running Functionality | ✅ |
| Collectible Coins | ✅ |
| Score Increases | ✅ |
| Three-Point Health System | ✅ |
| Enemy Contact Interaction | ✅ |
| Player Destruction | ✅ |
| Lose-State Trigger | ✅ |
| Collect-All-Coins Objective | ✅ |
| Destroy-All-Enemies Objective | ✅ |
| Canvas Lose UI | ✅ |
| Sprite Sheet Slicing | ✅ |
| Animation Clip Creation | ✅ |
| Animator Controller Setup | ✅ |
| Jumping Animation | ✅ |
| Running Animation Refinement | 🔄 |
| Full C# Source Documentation | 🔄 |
| Final Screenshot Collection | 🔄 |

</details>

### Status Legend

- ✅ Implemented
- 🔄 In progress
- ⚠️ Requires refinement
- ⬜ Not yet documented or verified

---

# 🚀 19. Future Improvements

The project provides a foundation for further development and refinement.

Potential next steps include:

| Area | Potential Improvement |
|---|---|
| Animation | Fix the running-animation glitch |
| Gameplay | Perform additional gameplay testing |
| UI | Review the presentation of game-state screens |
| Documentation | Add verified C# source code |
| Visuals | Add screenshots of the development process |
| Code Organization | Review script organization and responsibilities |
| Game Feel | Refine movement and animation consistency |

These improvements will help make the project easier to understand, maintain, and present as a technical portfolio piece.

---

# 📝 20. Final Reflection

This project provided an opportunity to work through several important parts of 2D game development using Unity and C#.

What made the assignment valuable was the combination of programming and visual development. Implementing movement, jumping, shooting, collectibles, scoring, health, and enemy interactions required thinking about how different mechanics contribute to a complete gameplay experience.

The animation workflow added another layer to the development process. Working with sprite sheets, creating animation clips, and configuring an Animator Controller demonstrated how visual assets can be organized and connected to player behavior.

The project also reinforced the importance of testing. Although the running mechanic works, its animation still needs refinement. Identifying that distinction is part of understanding how a game should be evaluated: a system can be functionally implemented while still having room for improvement.

Completing the work within a limited assignment timeframe also required managing the implementation of multiple features and prioritizing the core gameplay systems.

Ultimately, this project represents practical experience with Unity's 2D development tools, C# programming, animation workflows, and the integration of interconnected gameplay mechanics.

---

# 📂 Project Documentation

Additional project materials can be organized in the following structure as they become available.

```text
2D-Platformer-Test/
│
├── README.md
│
├── Assets/
│   ├── Scripts/
│   ├── Sprites/
│   ├── Animations/
│   ├── Prefabs/
│   └── Scenes/
│
├── Documentation/
│   ├── Code-Examples/
│   ├── Development-Notes/
│   └── Screenshots/
│
└── images/
    ├── gameplay.png
    ├── player-movement.png
    ├── player-jumping.png
    ├── shooting-system.png
    ├── collectible-coins.png
    ├── player-health.png
    ├── enemy-interaction.png
    ├── game-over-ui.png
    ├── sprite-sheet-slicing.png
    ├── running-animation.png
    ├── jumping-animation.png
    ├── animator-controller.png
    └── animator-state-machine.png
```

*The structure above is a suggested documentation layout, not a claim that every folder or file already exists in the Unity project.*

---

<p align="center">
  <strong>UNITY · C# · GAME DEVELOPMENT</strong>
  <br />
  <sub>Building gameplay systems, connecting mechanics, and learning through implementation.</sub>
</p>
