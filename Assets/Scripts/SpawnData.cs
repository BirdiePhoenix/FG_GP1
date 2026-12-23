using UnityEngine;

public class SpawnData : MonoBehaviour
{
    [Header("BlockChance")]
    [SerializeField] private int dirtBlockChance;
    [SerializeField] private int rockBlockChance;
    [SerializeField] private int obsidianBlockChance;
    
    [Header("CrystalChance")]
    [SerializeField] private int goldCrystalChance;
    [SerializeField] private int rainbowCrystalChance;

    public int DirtBlockChance => dirtBlockChance;
    public int RockBlockChance => rockBlockChance;
    public int ObsidianBlockChance => obsidianBlockChance;
    public int GoldCrystalChance => goldCrystalChance;
    public int RainbowCrystalChance => rainbowCrystalChance;

    // public static SpawnData Instance;
    //
    // private void Awake()
    // {
    //     if (!Instance)
    //     {
    //         Instance = this;
    //         //DontDestroyOnLoad(gameObject);
    //     }
    //     else
    //     {
    //         //Destroy(gameObject);
    //     }
    // }
}
