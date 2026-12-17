using UnityEngine;

public enum PlayerStance
{
    Mounted,
    Standing,
    Crouched
}

// The contract: the player side provides it, the animals read it.
public interface IPlayerInfo
{
    PlayerStance Stance { get; }
    bool RifleUp { get; }               // rifle drawn, rising or being reloaded
    Transform DetectionPoint { get; }   // the horse when mounted, the player on foot
    void Stun(float seconds);           // NEW: the buck's hit
}