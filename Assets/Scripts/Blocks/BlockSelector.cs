using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;


public enum _BlockType
{
    DIRT,
    STONE,
    OBSIDIAN,
    BEDROCK,
    GOLDCRYSTAL,
    RAINBOWCRYSTAL
}
public class BlockSelector : MonoBehaviour
{
    // [Header("References")] 
    // [SerializeField] private Diggable diggable;
    // [Header("SpriteLists")]
    // [SerializeField] private Sprite[] dirtSprites;
    // [SerializeField] private Sprite[] rockSprites;
    // [SerializeField] private Sprite[] obsidianSprites;
    // [SerializeField] private Sprite[] goldSprites;
    // [SerializeField] private Sprite[] rainbowSprites;
    //
    // private Sprite[] sprites;
    // private SpriteRenderer spriteRenderer;
    // private int spriteLevel = 0;
    // private float randomNum;
    //
    // public Sprite[] Sprites { get => Sprites; }
    // public int SpriteLevel { get => spriteLevel; set => spriteLevel = value; }
    //
    // private BlockType blockType;
    // public BlockType BlockType => blockType;
    //
    // public void ChangeBlockType(BlockType type)
    // {
    //     blockType = type;
    // }
    //
    //
    // private void Start()
    // {
    //     spriteRenderer = GetComponent<SpriteRenderer>();
    //     SelectBlock();
    // }
    //
    // public void ChangeSprite()
    // {
    //     if (spriteLevel < sprites.Length-1)
    //     {
    //         spriteLevel++;
    //         spriteRenderer.sprite = sprites[spriteLevel];
    //     }
    // }
    //
    // #region Setup Region
    //
    // public void GenerateBlockTypes()
    // {
    //     if (diggable._crystalDropType == CrystalDropType.NONE)
    //     {
    //         SelectBlock();
    //     }
    //     else
    //     {
    //         SelectCrystalBlock();
    //     }
    // }
    //
    // private void SelectBlock()
    // {
    //     int randomNum = Random.Range(0,3);
    //     if (randomNum == 0)
    //     {
    //         blockType = BlockType.DIRT;
    //     }
    //     else if (randomNum == 1)
    //     {
    //         blockType = BlockType.STONE;
    //     }
    //     else if(randomNum == 2)
    //     {
    //         blockType = BlockType.OBSIDIAN;
    //     }
    //     else
    //     {
    //         throw new InvalidOperationException("Out of range!");
    //     }
    //     
    //     switch (blockType) 
    //     {
    //         case BlockType.DIRT:
    //             sprites = dirtSprites;
    //             spriteRenderer.sprite = sprites[spriteLevel];
    //             diggable.Health = 1;
    //             break;
    //         case BlockType.STONE:
    //             sprites = rockSprites;
    //             spriteRenderer.sprite = sprites[spriteLevel];
    //             diggable.Health = 2;
    //             break;
    //         case BlockType.OBSIDIAN:
    //             sprites = obsidianSprites;
    //             spriteRenderer.sprite = sprites[spriteLevel];
    //             diggable.Health = 3;
    //             break;
    //         default:
    //             throw new InvalidOperationException("Not a valid Block Type!");
    //     }
    // }
    //
    // public void SelectCrystalBlock()
    // {
    //     int randomNum = Random.Range(0,2);
    //
    //     if (randomNum == 0)
    //     {
    //         blockType = BlockType.GOLDCRYSTAL;
    //     }
    //     else if (randomNum == 1)
    //     {
    //         blockType = BlockType.RAINBOWCRYSTAL;
    //     }
    //     else
    //     {
    //         throw new InvalidOperationException("Out of range!");
    //     }
    //
    //     switch (blockType) 
    //     {
    //         case BlockType.GOLDCRYSTAL:
    //             sprites = goldSprites;
    //             spriteRenderer.sprite = sprites[spriteLevel];
    //             diggable.Health = 2;
    //             break;
    //         case BlockType.RAINBOWCRYSTAL:
    //             sprites = rainbowSprites;
    //             spriteRenderer.sprite = sprites[spriteLevel];
    //             diggable.Health = 5;
    //             break;
    //         default:
    //             throw new InvalidOperationException("Not a valid Block Type!");
    //     }
    // }
    // #endregion
    //
    // #region Audio Region
    //
    // public void TriggerHitSound()
    // {
    //     SoundType hitSound = HitSoundTypeSelector(blockType);
    //     SoundManager.Instance.PlaySound2D(hitSound);
    // }
    //
    // public void TriggerBreakSound()
    // {
    //     SoundType breakSound = BreakSoundTypeSelector(blockType);
    //     SoundManager.Instance.PlaySound2D(breakSound);
    // }
    //
    // private SoundType HitSoundTypeSelector(BlockType currentBlockType)
    // {
    //     switch (currentBlockType) 
    //     {
    //         case BlockType.DIRT:
    //             return SoundType.DIRTHIT;
    //         case BlockType.STONE:
    //             return SoundType.STONEHIT;
    //         case BlockType.OBSIDIAN:
    //             return SoundType.OBSIDIANHIT;
    //         case BlockType.BEDROCK:
    //             return SoundType.BEDROCKHIT;
    //         case BlockType.GOLDCRYSTAL:
    //             return SoundType.STONEHIT;
    //         case BlockType.RAINBOWCRYSTAL:
    //             return SoundType.OBSIDIANHIT;
    //         default:
    //             throw new InvalidOperationException("That's not a valid BlockType!");
    //     }
    // }
    //
    // private SoundType BreakSoundTypeSelector(BlockType currentBlockType)
    // {
    //     switch (currentBlockType) 
    //     {
    //         case BlockType.DIRT:
    //             return SoundType.DIRTBREAK;
    //         case BlockType.STONE:
    //             return SoundType.STONEBREAK;
    //         case BlockType.OBSIDIAN:
    //             return SoundType.OBSIDIANBREAK;
    //         case BlockType.BEDROCK:
    //             return SoundType.BEDROCKHIT;
    //         case BlockType.GOLDCRYSTAL:
    //             return SoundType.STONEBREAK;
    //         case BlockType.RAINBOWCRYSTAL:
    //             return SoundType.OBSIDIANBREAK;
    //         default:
    //             throw new InvalidOperationException("That's not a valid BlockType!");
    //     }
    // }
    // #endregion 
}
