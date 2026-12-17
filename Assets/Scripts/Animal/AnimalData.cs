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
    public float reactionTime;
    public float runSpeed;
    public float runDistance;
    public float turnDistance;

    public float MountedTriggerDistance;
    public float StandingTriggerDistance;
    public float CrouchedTriggerDistance;

    /*public float idle*/
    [Header("Roaming")]
    public float roamRadius;       
    public float walkSpeed;        
    public float roamPauseTime;    
    
    [Header("Optional (only some animals)")]
    public float closeTriggerDistance;
    public float closeReactionTime;
    public float stunDuration;
    public bool isLarge = false;

    [Header("Sounds")]
    public SoundData walkingSoundData;
    public SoundData crySoundData;
    public SoundData dyingSoundData;
    public float stepDistance = 0.1f; // pour la distance entre les sons des bruits de pas

}
