using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using Random = UnityEngine.Random;

public enum CrystalDropType
{
    NONE,
    SMALL,
    BIG
}

public enum BlockType
{
    DIRT,
    STONE,
    OBSIDIAN,
    BEDROCK,
    GOLDCRYSTAL,
    RAINBOWCRYSTAL
}

public class Diggable : MonoBehaviour
{
    [SerializeField] float pointGain;
    [SerializeField] private GameObject smallCrystalPreFab;
    [SerializeField] private GameObject bigCrystalPreFab;
    
    [Header("SpriteLists")]
    [SerializeField] private Sprite[] dirtSprites;
    [SerializeField] private Sprite[] rockSprites;
    [SerializeField] private Sprite[] obsidianSprites;
    [SerializeField] private Sprite[] goldSprites;
    [SerializeField] private Sprite[] rainbowSprites;
    
    [SerializeField]private float health;
    private int crystalAmount = 0;

    public float Health { get => health; set => health = value; }
    public CrystalDropType crystalDropType;

    [Header("FromBlockSelector")]
    private int spriteLevel = 0;
    private Sprite[] sprites;
    private BlockType blockType;
    private SpawnData spawnData;
    
    //Test
    SpriteRenderer spriteRenderer;
    float maxHealth;
    Color startColor;
    
    private void Start()
    {
        maxHealth = health;
        spriteRenderer = GetComponent<SpriteRenderer>();
        spawnData = GetComponent<SpawnData>();
        //startColor = sr.color;
        GenerateBlockTypes();
    }
    [SerializeField] GameObject breakPrefab;
    /// <summary>
    /// Deals Damage to the breakable object. If its health goes to 0 it breaks and returns true otherwise returns false
    /// </summary>
    /// <param name="playerId"></param>
    /// <returns></returns>
    public bool OnHitBreak(int playerId)
    {
        
        health -= 1;
        TriggerHitSound();
        if (health > 0)
        {
            ChangeSprite();
        }

        if (health <= 1)
        {
            SpawnCrystal(crystalDropType);
        }
        
        if (health <= 0)
        {
            if (breakPrefab != null)
            {
                Instantiate(breakPrefab, transform.position, quaternion.identity);
            }
            
            TriggerBreakSound();
            PointSystem.Instance.AddScore(playerId,pointGain);
            Destroy(gameObject);
            
            return true;
        }
        return false;
    }

    private void SpawnCrystal(CrystalDropType crystalDropType)
    {
        crystalAmount++;

        for (int i = 0; i < crystalAmount; i++)
        {
            switch (crystalDropType)
            {
                case CrystalDropType.NONE:
                    break;
                case CrystalDropType.SMALL:
                    Instantiate(smallCrystalPreFab, transform.position, quaternion.identity);
                    break;
                case CrystalDropType.BIG:
                    Instantiate(bigCrystalPreFab, transform.position, quaternion.identity);
                    break;
                default:
                    throw new InvalidOperationException("Not a valid CrystalType!");
            }
        }
    }
    
    //Moved BlockSelector code here
    #region Block Type Setup
    
    public void ChangeSprite()
    {
        if (spriteLevel < sprites.Length-1)
        {
            spriteLevel++;
            spriteRenderer.sprite = sprites[spriteLevel];
        }
    }

    public void GenerateBlockTypes()
    {
        if (crystalDropType == CrystalDropType.NONE)
        {
            SelectBlock();
        }
        else
        {
            SelectCrystalBlock();
        }
    }
    
    private void SelectBlock()
    {
        int randomNum = Random.Range(1,10);
        if (randomNum < spawnData.DirtBlockChance && spawnData.DirtBlockChance >= 1)
        {
            blockType = BlockType.DIRT;
        }
        else if (randomNum < (spawnData.DirtBlockChance + spawnData.RockBlockChance)
                 && spawnData.RockBlockChance >= 1)
        {
            blockType = BlockType.STONE;
        }
        else if(randomNum <= 10)
        {
            blockType = BlockType.OBSIDIAN;
        }
        else
        {
            throw new InvalidOperationException("Out of range!");
        }
        
        switch (blockType) 
        {
            case BlockType.DIRT:
                sprites = dirtSprites;
                spriteRenderer.sprite = sprites[spriteLevel];
                Health = 1;
                break;
            case BlockType.STONE:
                sprites = rockSprites;
                spriteRenderer.sprite = sprites[spriteLevel];
                Health = 2;
                break;
            case BlockType.OBSIDIAN:
                sprites = obsidianSprites;
                spriteRenderer.sprite = sprites[spriteLevel];
                Health = 3;
                break;
            default:
                throw new InvalidOperationException("Not a valid Block Type!");
        }
    }

    public void SelectCrystalBlock()
    {
        int randomNum = Random.Range(1,10);

        if (randomNum < spawnData.GoldCrystalChance && spawnData.GoldCrystalChance >= 1)
        {
            crystalDropType = CrystalDropType.SMALL;
            blockType = BlockType.GOLDCRYSTAL;
        }
        else if(spawnData.RainbowCrystalChance >= 1)
        {
            crystalDropType = CrystalDropType.BIG;
            blockType = BlockType.RAINBOWCRYSTAL;
        }
        else if(randomNum < 1)
        {
            crystalDropType = CrystalDropType.NONE;
        }
        else
        {
            throw new InvalidOperationException("Out of range!");
        }
        

        // if (_crystalDropType == CrystalDropType.SMALL)
        // {
        //     blockType = BlockType.GOLDCRYSTAL;
        // }
        // else if (_crystalDropType == CrystalDropType.BIG)
        // {
        //     blockType = BlockType.RAINBOWCRYSTAL;
        // }
        // else
        // {
        //     throw new InvalidOperationException("Out of range!");
        // }

        switch (crystalDropType) 
        {
            case CrystalDropType.SMALL:
                sprites = goldSprites;
                spriteRenderer.sprite = sprites[spriteLevel];
                Health = 2;
                break;
            case CrystalDropType.BIG:
                sprites = rainbowSprites;
                spriteRenderer.sprite = sprites[spriteLevel];
                Health = 5;
                break;
            case CrystalDropType.NONE:
                break;
            default:
                throw new InvalidOperationException("Not a valid Block Type!");
        }
    }
    #endregion

    #region Audio Region
    
    public void TriggerHitSound()
    {
        SoundType hitSound = HitSoundTypeSelector(blockType);
        SoundManager.Instance.PlaySound2D(hitSound);
    }

    public void TriggerBreakSound()
    {
        SoundType breakSound = BreakSoundTypeSelector(blockType);
        SoundManager.Instance.PlaySound2D(breakSound);
    }

    private SoundType HitSoundTypeSelector(BlockType currentBlockType)
    {
        switch (currentBlockType) 
        {
            case BlockType.DIRT:
                return SoundType.DIRTHIT;
            case BlockType.STONE:
                return SoundType.STONEHIT;
            case BlockType.OBSIDIAN:
                return SoundType.OBSIDIANHIT;
            case BlockType.BEDROCK:
                return SoundType.BEDROCKHIT;
            case BlockType.GOLDCRYSTAL:
                return SoundType.STONEHIT;
            case BlockType.RAINBOWCRYSTAL:
                return SoundType.OBSIDIANHIT;
            default:
                throw new InvalidOperationException("That's not a valid BlockType!");
        }
    }
    
    private SoundType BreakSoundTypeSelector(BlockType currentBlockType)
    {
        switch (currentBlockType) 
        {
            case BlockType.DIRT:
                return SoundType.DIRTBREAK;
            case BlockType.STONE:
                return SoundType.STONEBREAK;
            case BlockType.OBSIDIAN:
                return SoundType.OBSIDIANBREAK;
            case BlockType.BEDROCK:
                return SoundType.BEDROCKHIT;
            case BlockType.GOLDCRYSTAL:
                return SoundType.STONEBREAK;
            case BlockType.RAINBOWCRYSTAL:
                return SoundType.OBSIDIANBREAK;
            default:
                throw new InvalidOperationException("That's not a valid BlockType!");
        }
    }
    #endregion 
}
