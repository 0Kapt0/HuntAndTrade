using System;
using UnityEngine;

public class WeaponAmmo : MonoBehaviour
{
    public event Action<int, int> AmmoChanged;

    private WeaponData weaponData;
    private int magazineAmmo;
    private int reserveAmmo;

    public int MagazineAmmo => magazineAmmo;
    public int ReserveAmmo => reserveAmmo;
    public bool IsMagazineEmpty => magazineAmmo <= 0;
    public bool CanReload => reserveAmmo > 0 && magazineAmmo < weaponData.MagazineSize;



    public void Initialize(WeaponData data)
    {
        weaponData = data;
        magazineAmmo = weaponData.MagazineSize;
        reserveAmmo = Mathf.Min(weaponData.StartingReserveAmmo, weaponData.MaxReserveAmmo);
        NotifyAmmoChanged();
    }

    public bool TryConsumeRound()
    {
        if (IsMagazineEmpty)
        {
            return false;
        }

        magazineAmmo--;
        NotifyAmmoChanged();
        return true;
    }

    public bool Reload()
    {
        if (!CanReload)
        {
            return false;
        }

        int missingRounds = weaponData.MagazineSize - magazineAmmo;
        int movedRounds = Mathf.Min(missingRounds, reserveAmmo);

        magazineAmmo += movedRounds;
        reserveAmmo -= movedRounds;
        NotifyAmmoChanged();
        return true;
    }

    public void RefillToFull()
    {
        magazineAmmo = weaponData.MagazineSize;
        reserveAmmo = weaponData.MaxReserveAmmo;
        NotifyAmmoChanged();
    }

    public void AddReserveAmmo(int amount)
    {
        reserveAmmo = Mathf.Clamp(reserveAmmo + amount, 0, weaponData.MaxReserveAmmo);
        NotifyAmmoChanged();
    }

    private void NotifyAmmoChanged()
    {
        AmmoChanged?.Invoke(magazineAmmo, reserveAmmo);
    }
}