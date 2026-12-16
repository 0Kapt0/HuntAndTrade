using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Sauvegarde / chargement des touches personnalisées, partagé entre le menu et le joueur.
public static class KeyBindingStorage
{
    private const string PrefsKey = "InputBindingOverrides";

    // Déclenché à chaque modification des touches
    public static event Action BindingsChanged;

    public static void Save(InputActionAsset asset)
    {
        PlayerPrefs.SetString(PrefsKey, asset.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
        BindingsChanged?.Invoke();
    }

    // Applique les touches sauvegardées sur n'importe quelle instance du même asset.
    // Si rien n'est sauvegardé (ou après un reset), on revient aux touches par défaut.
    public static void Load(InputActionAsset asset)
    {
        string json = PlayerPrefs.GetString(PrefsKey, "");

        if (string.IsNullOrEmpty(json))
            asset.RemoveAllBindingOverrides();
        else
            asset.LoadBindingOverridesFromJson(json);
    }

    // Remet les touches par défaut partout (menu, joueur...)
    public static void ResetToDefault(InputActionAsset asset)
    {
        asset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(PrefsKey);
        PlayerPrefs.Save();
        BindingsChanged?.Invoke();
    }
}