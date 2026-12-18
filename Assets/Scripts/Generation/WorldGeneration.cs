

using System.Collections.Generic;

using UnityEngine;

public class WorldGeneration : MonoBehaviour
{

    [SerializeField] int maxCrystalsPerChunk=140;
    List<List<Vector2>> gemPositionsAll = new List<List<Vector2>>();
   
    [SerializeField] int maxRadius = 8;
    [SerializeField] GameObject colliderPrefab;
   
    [SerializeField] LayerMask spawnLayer;
    [SerializeField] Vector2[] multiplier;
    [SerializeField] float worldDistanceToEdgeX;
    [SerializeField] float worldDistanceToEdgeY;
    [SerializeField] Transform centerPosition;
    int giveUpInt=0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gemPositionsAll.Add(new List<Vector2>());
        gemPositionsAll.Add(new List<Vector2>());
        gemPositionsAll.Add(new List<Vector2>());
        gemPositionsAll.Add(new List<Vector2>());
        int listIndex = 0;
        foreach (List<Vector2> gemPositions in gemPositionsAll) //adds the gems in four quadrants so they are more evenly distributed
        {
           
            for (int i = 0; i < maxCrystalsPerChunk; i++)
            {
                giveUpInt = 0;
                bool validLocation = false;
                Vector2 randomPosition = Vector2.zero;
                while (!validLocation)
                {
                    randomPosition = new Vector2(Random.Range(worldDistanceToEdgeX * multiplier[listIndex].x, 0), Random.Range(worldDistanceToEdgeY * multiplier[listIndex].y, 0));
                    randomPosition += (Vector2)centerPosition.position;
                    transform.position = randomPosition;

                    Collider2D[] overlaps = Physics2D.OverlapCircleAll(transform.position, maxRadius,spawnLayer);
                   
                    if (overlaps.Length < 1) //checks for other already placed gems within a distance
                        validLocation = true;
                    else 
                        giveUpInt++;
                    if (giveUpInt > 5)
                    {
                      
                        giveUpInt = 0;
                        break;
                    }
                    if (validLocation)
                    {
                        //add random position to list if it is not already in list

                        gemPositions.Add(randomPosition);
                        
                        CircleCollider2D gemCollider =Instantiate(colliderPrefab, randomPosition, Quaternion.identity).GetComponent<CircleCollider2D>();
                        gemCollider.radius = maxRadius;
                        
                    }
                }
                
               
            }
            listIndex++;
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
}
