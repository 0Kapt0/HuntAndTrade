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
            // TODO: replace IsMounted with the real name of your "on the horse" bool
            if (playerController.IsMounted) return PlayerStance.Mounted;

            // crouching does not exist yet: add the check here when it does
            return PlayerStance.Standing;
        }
    }

    public bool RifleUp
    {
        get { return playerShooting.State != WeaponState.Holstered; }
    }

    public Transform DetectionPoint
    {
        // TODO: same bool as above
        get { return playerController.IsMounted ? horse : transform; }
    }
}