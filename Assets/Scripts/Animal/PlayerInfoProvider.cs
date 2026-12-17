using UnityEngine;

// Bridges the player scripts and the animals. Put it on the object tagged "Player".
public class PlayerInfoProvider : MonoBehaviour, IPlayerInfo
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private Transform horse;

    public PlayerStance Stance
    {
        get
        {
            if (playerController.IsMounted) return PlayerStance.Mounted;
            if (playerController.IsCrouching) return PlayerStance.Crouched;   // NEW
            return PlayerStance.Standing;
        }
    }

    public bool RifleUp
    {
        get { return playerShooting.State != WeaponState.Holstered; }
    }

    public Transform DetectionPoint
    {
        get { return playerController.IsMounted ? horse : transform; }
    }

    // NEW
    public void Stun(float seconds)
    {
        playerController.Stun(seconds);
    }
}