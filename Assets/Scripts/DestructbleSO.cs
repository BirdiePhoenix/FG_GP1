using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DestructbleSO", menuName = "Scriptable Objects/DestructbleSO")]
[Serializable]
public class DestructbleSO : ScriptableObject
{
    public float health;
    [SerializeField] private int amountOfHits;
    public Sprite[] sprites;
}
