using UnityEngine;

[CreateAssetMenu(fileName = "New Gem", menuName = "Gems/Gem data")]
public class GemData : ScriptableObject
{
    [SerializeField] private float _gemValue = 25f;
    [SerializeField] private string _gemName;
    [SerializeField] private int _spawnChance;
    [SerializeField] private Sprite _spriteImage;
    [SerializeField] private SoundType _soundType;

    public float GemValue => _gemValue;

    public int SpawnChance => _spawnChance;

    public Sprite GemSprite => _spriteImage;

    public SoundType SoundType => _soundType;

}
