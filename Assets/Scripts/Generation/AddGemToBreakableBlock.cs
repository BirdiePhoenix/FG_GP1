using UnityEngine;

public class AddGemToBreakableBlock : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Collider2D wallCheck= Physics2D.OverlapCircle(transform.position, 1, wallLayer);
        if (wallCheck)
        {
            if (wallCheck.GetComponent<Diggable>() != null)
            {
                // int randomNum = Random.Range(0,11);
                //
                // if (randomNum < SpawnData.Instance.GoldCrystalChance)
                // {
                //     wallCheck.GetComponent<Diggable>().ChangeCrystalType(CrystalDropType.SMALL);
                // }
                // else
                // {
                //     wallCheck.GetComponent<Diggable>().ChangeCrystalType(CrystalDropType.BIG);
                // }
               wallCheck.GetComponent<Diggable>().SelectCrystalBlock();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    [SerializeField] LayerMask wallLayer;

}
