using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Animal Data", menuName = "Animal Data")]
public class AnimalData : ScriptableObject
{
    [Header("Animal Info")]
    public string animalName;
    public HuntedAnimal animalType;
    public GameObject animalPrefab;
    public List<BiomeType> spawnBiomes;

    [Header("Animal Stats")]
    public float triggerDistance;
    public float reactionTime;
    public float runSpeed;
    public float runDistance;
    public float turnDistance;

    [Header("Roaming")]
    public float roamRadius;       
    public float walkSpeed;        
    public float roamPauseTime;    
    
    [Header("Optional (only some animals)")]
    public float closeTriggerDistance;
    public float closeReactionTime;
    public float stunDuration;
    public bool isLarge = false;
}
