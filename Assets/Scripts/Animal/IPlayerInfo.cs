using UnityEngine;

public enum PlayerStance
{
    Mounted,
    Standing,
    Crouched
}


public interface IPlayerInfo
{
    PlayerStance Stance { get; }
    bool RifleUp { get; }               
    Transform DetectionPoint { get; }   // the horse when mounted, the player on foot
}