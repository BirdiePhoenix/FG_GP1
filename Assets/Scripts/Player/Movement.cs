using System.Collections;
using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Movement : MonoBehaviour
{

    float lerpTime;


    [SerializeField] float moveSpeed;
    [SerializeField] float distance;
  

    float lerpAngle;
    float startAngle;

   
    [SerializeField] LayerMask wallLayerMask;
    [SerializeField] LayerMask playerLayerMask;
    [SerializeField] Transform spawnPosition;

    public Vector3 GetSpawnPosition => spawnPosition.position;
  
    BoxCollider2D collider;
    bool bumped;
    float bumpDistance=0.5f;
    /// <summary>
    ///called from playerManager
    /// </summary>
    /// <param name="spawnTransform"></param>
    public void SetSpawnPosition(Transform spawnTransform)
    {
        spawnPosition = spawnTransform;
    }

    Vector3 circleCenter=Vector3.zero;
    float startCircleAngle;
    float nextAngle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    PlayerID id;
    
    private void Awake()
    {

        
        collider=GetComponent<BoxCollider2D>();
       
       
        lerpTime = 1;
        id = GetComponent<PlayerIdentifier>().ID;
        SetCirclePos(1);
        OnRespawn();
    
    }
    /// <summary>
    /// sets the player back to the respawn position, called from the playermanager
    /// </summary>
    public void OnRespawn()
    {
        transform.position = spawnPosition.position;
        lerpTime = 1;
    }
    private void Start()
    {
        if(GameManager.Instance!=null)
            GameManager.Instance.SetPlayer(GetComponent<PlayerInput>());
    }
    float lastDistanceBeforeBump = 0;

    /// <summary>
    /// Rotates the player from the DPad input
    /// </summary>
    /// <param name="context"></param>
    public void OnMove(InputValue Input) //despite being named onmove its the rotate function :P
    {
        if (lerpTime < 1)  //only rotate if standing still
            return;
        Vector2 input = Input.Get<Vector2>();
        if (input == Vector2.zero) 
            return;
      
        float angle = Vector2.SignedAngle(Vector2.up, input); //gets the angle to rotate to
       
        transform.eulerAngles = new Vector3(0, 0, angle); //rotates the player
    }

    /// <summary>
    /// Sets the position of the circle the player should be rotated around. the directions should be 1 (right) or -1 (left) 
    /// </summary>
    /// <param name="direction"></param>
    void SetCirclePos(int direction)
    {
        circleCenter=transform.position+(transform.right*direction*distance);
    }
    // Update is called once per frame
    void Update()
    {
        if (bumped) return; //stops the movement if you hit something recently
        if (lerpTime < 1)
        {
            lerpTime += Time.deltaTime * moveSpeed;
            lerpTime = Mathf.Clamp(lerpTime, 0, 1);
            UpdatePositionAndRotation();
        }
            
           
        
     
    }
    void WallBounce(Collider2D bumpedObject)
    {
        lastDistanceBeforeBump = lerpTime;
        bool breakable = bumpedObject.gameObject.CompareTag("Breakable");
        if (breakable)
        {
            if (bumpedObject.GetComponent<Diggable>().OnHitBreak((int)id))
            {
                // if you deal the last hit on a breakable object you dont bump and go straight through it
                return;
            }
        }
        else
        {
            SoundManager.Instance.PlaySound2D(SoundType.BEDROCKHIT);
        }
        if (bumpedObject.gameObject.CompareTag("Player"))
        {
            //checks if you hit a player and makes it so you dont change direction after the bump
            breakable = true;
        }
        StartCoroutine(Bump(breakable));
        //move player back

        UpdatePositionAndRotation();

        //stop player from moving further
    }
    /// <summary>
    /// The Bump function works by lowering the lerptime and therefore moving the player to where it was earlier
    /// </summary>
    /// <param name="turnAround"></param>
    /// <returns></returns>
    IEnumerator Bump(bool turnAround)
    {

        bumped = true; //stops player from moving mid bump
        float newTime = lastDistanceBeforeBump - bumpDistance;
        //print(lastDistanceBeforeBump + ", " + newTime);
        if (newTime > lastDistanceBeforeBump)
        {
            print("ono");
        }
        bumpDistance -= 0.05f; // the next bump will be shorter
        bumpDistance = Mathf.Clamp(bumpDistance, 0.05f, 1);
        newTime = Mathf.Clamp(newTime,0,1);
        if(!turnAround)  //turns the player around if it hits an unbreakable wall so you dont get stuck
            startAngle = transform.eulerAngles.z + 90;
   
        while (lerpTime > newTime)
        {
            lerpTime -= Time.deltaTime*moveSpeed;
            lerpTime = Mathf.Clamp(lerpTime, 0, 1);
            UpdatePositionAndRotation();
            yield return new WaitForEndOfFrame();

        }
        bumped = false;
       
        lerpTime = 1;
        if (WallCheck()) // if after the bump you end up still inside a wall teleport player to the last position where it wasn't in a wall. That's my "i give up" solution
        {
            transform.position = lastNotWallPosition;
        }

      
      
    }
    
    float RoundToNearestMultipleOf(int roundTo,float number)
    {
        
        float roundeNumber = Mathf.Round(number / roundTo) * roundTo;
        return roundeNumber;
    }

    /// <summary>
    /// debug thing that doesnt matter anymore
    /// </summary>
    /// <param name="Input"></param>
    public void OnChangeSpeed(InputValue Input) 
    {
        Vector2 inputValue = Input.Get<Vector2>();
        moveSpeed += inputValue.y;
        distance += inputValue.x;
    }

    public void OnLeft() => StartMove(1);

    float currentCircleAngle = 0;
    Collider2D WallCheck()
    {
        return Physics2D.OverlapBox(transform.position, collider.size, 0, wallLayerMask);
    }
    void CollisionCheck()
    {
        Collider2D playerCheck = Physics2D.OverlapBox(transform.position + transform.up, collider.size * 1.5f, 0, playerLayerMask); //checks for a player infront of the player when moving


        if (playerCheck)
        {
            if (playerCheck != collider)//makes sure you didnt hit yourself
            {

                Collider2D hitCollider = playerCheck;

                bumpDistance = 1; //makes sure you always bounce the max distance from a player
                WallBounce(hitCollider); //bounces of player
                hitCollider.GetComponent<PlayerHealth>().Hit(); //damages other player
            }

        }

        if (lerpTime >= 1) //when movement is done snap player rotation 
        {
            transform.eulerAngles = new Vector3(0, 0, RoundToNearestMultipleOf(90, transform.eulerAngles.z));
            bumpDistance = 0.5f;
        }


        Collider2D wallCheck = WallCheck(); //check 
        if (wallCheck)
            WallBounce(wallCheck);
        else
            lastNotWallPosition= transform.position; // sets the last not wall position which is used to get players unstuck from walls
        
}
    Vector3 lastNotWallPosition;
    /// <summary>
    /// sets the players position and rotation based on the angle it should be around the circle
    /// </summary>
    void UpdatePositionAndRotation()
    {

        //transform.position = Vector3.Slerp(startPos, slerpPos, slerpTime);

         currentCircleAngle = Mathf.Lerp(startCircleAngle, nextAngle, lerpTime); // gets the current angle based on the lerpTime variable
        float x = Mathf.Cos(currentCircleAngle) * distance; // gets the x position on the circle the player should be at
        float y = Mathf.Sin(currentCircleAngle) * distance;// gets the y position on the circle the player should be at
       
        transform.position = new Vector3(circleCenter.x + x, circleCenter.y + y, 0);
        transform.eulerAngles = new Vector3(0, 0, Mathf.Lerp(startAngle, lerpAngle, lerpTime));
        if(!bumped)
            CollisionCheck();
    }
    /// <summary>
    /// Starts a player movement, if the direction is 1 you move right if its -1 then you go left. The movement works by making a circle next to the player and orbiting the player around it for 90 degrees
    /// </summary>
    /// <param name="direction"></param>
    void StartMove(int direction)
    {
    
        SetCirclePos(-direction);
        lerpTime = 0;
      
        // calculates the angle the player should be rotated to
        startAngle = transform.eulerAngles.z;
        lerpAngle = startAngle + 90*direction;

     
        
        //calculate the angle from the circle
        Vector2 angleDirection = transform.position - circleCenter;
        startCircleAngle = Mathf.Atan2(angleDirection.x, angleDirection.y);
       


       
        startCircleAngle *= -1;
        startCircleAngle += 90* Mathf.Deg2Rad;
        
        // calculates the angle on the circle the player should end up at
        nextAngle = startCircleAngle + (90*direction) * Mathf.Deg2Rad;

      

        UpdatePositionAndRotation();
    }
    public void OnRight() => StartMove(-1);

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawCube(transform.position + transform.up,Vector2.one);
        Gizmos.DrawWireSphere(circleCenter, distance);
    }


    //arctan(k⋅sinx)/arctank



}
