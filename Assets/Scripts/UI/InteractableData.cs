using UnityEngine;
using UnityEngine.InputSystem;

public static class InteractableData
{
    public enum AnimalName { None, Horse, Badger, Boar, Buck, Coyote, Elk, Fox, Rabbit, Racoon, Turkey, Butcher }

    [HideInInspector] public const string MAP_NAME = "Player";
    [HideInInspector] public const string INTERACT_ACTION = "Interact";
    [HideInInspector] public const string MOUNT_ACTION = "Mount/Dismount";

    private static InputActionAsset asset;

    public static bool UseGamepad { get; set; } = false;

    public static void Initialize(InputActionAsset inputAsset)
    {
        asset = inputAsset;
    }

    public static string ApplyText(AnimalName name)
    {
        string keyText = GetKeyString(name);

        if (name == AnimalName.Horse)
        {
            return $"[{keyText}] Ride Horse";
        }
        else if (name == AnimalName.Butcher)
        {
            return $"[{keyText}] Talk to Butcher";
        }
        else if (name != AnimalName.None)
        {
            return $"[{keyText}] to collect {name}";
        }

        else
        {
            return $"[{keyText}] to interact with this animal";
        }
    }

    private static string GetKeyString(AnimalName name)
    {
        string actionName = name == AnimalName.Horse ? MOUNT_ACTION : INTERACT_ACTION;
        return GetBindingDisplay(actionName);
    }

    public static string GetBindingDisplay(string actionName)
    {
        InputAction action = FindAction(actionName);
        if (action == null)
        {
            Debug.LogWarning($"[InteractableData] Action '{actionName}' introuvable.");
            return "?";
        }

        string devicePrefix = UseGamepad ? "<Gamepad>" : "<Keyboard>";

        for (int i = 0; i < action.bindings.Count; i++)
        {
            InputBinding binding = action.bindings[i];
            if (binding.isComposite || binding.isPartOfComposite) continue;

            if (binding.effectivePath.StartsWith(devicePrefix))
                return action.GetBindingDisplayString(i);
        }

        // Aucun binding pour ce périphérique : on affiche le premier disponible
        return action.GetBindingDisplayString(0);
    }

    private static InputAction FindAction(string actionName)
    {
        if (asset != null)
            return asset.FindAction($"{MAP_NAME}/{actionName}");

        return InputSystem.actions != null
            ? InputSystem.actions.FindAction($"{MAP_NAME}/{actionName}")
            : null;
    }
    public static void SyncOverrides()
    {
        if (asset != null)
        {
            KeyBindingStorage.Load(asset);
        }
    }
}