using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class KeyBinding : MonoBehaviour
{
    enum Key { MoveForward, MoveBackward, MoveLeft, MoveRight, Shoot, IronSights, DrawHolster, CollectDeliver, MountDesmount, Pause, Reload, DisplayQuest, Drop, Sprint, Crouch }

    [SerializeField] Key key;
    [SerializeField] InputActionAsset inputAsset;
    [SerializeField] string actionMapName = "Player";

    private TMP_Text keyText;
    private InputAction action;
    private int bindingIndex = -1;
    private InputActionRebindingExtensions.RebindingOperation rebindOperation;
    bool isBinding = false;

    private void Awake()
    {
        if (keyText == null) { keyText = GetComponentInChildren<TMP_Text>(); }

        // Load des touches déjà configs par le joueur
        if (inputAsset != null) KeyBindingStorage.Load(inputAsset);

        ResolveBinding();
    }

    private void OnEnable()
    {
        // Rafraîchit le texte quand une autre touche change (doublon échangé, reset...)
        KeyBindingStorage.BindingsChanged += RefreshText;
        RefreshText();
    }

    private void OnDisable()
    {
        KeyBindingStorage.BindingsChanged -= RefreshText;

        // Si le menu se ferme pendant la capture, on annule proprement
        if (isBinding) rebindOperation?.Cancel();
    }

    private void OnDestroy()
    {
        rebindOperation?.Dispose();
    }

    public void OnClick()
    {
        if (isBinding || action == null || bindingIndex < 0) return;

        isBinding = true;
        EditKey();
    }

    public void EditKey()
    {
        if (isBinding)
        {
            keyText.text = "...";
            StartRebinding();
        }
        else
        {
            RefreshText();
        }
    }

    // Attend que l'utilisateur appuie sur une touche (ou un bouton de souris)
    private void StartRebinding()
    {
        // L'action doit être désactivée pendant le rebind
        bool wasEnabled = action.enabled;
        if (wasEnabled) action.Disable();

        string oldPath = action.bindings[bindingIndex].effectivePath;

        rebindOperation = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithControlsHavingToMatchPath("<Mouse>")
            .WithControlsExcluding("<Mouse>/position")
            .WithControlsExcluding("<Mouse>/delta")
            .WithControlsExcluding("<Mouse>/scroll")
            .WithCancelingThrough("<Keyboard>/backspace")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(op =>
            {
                SwapDuplicates(oldPath);
                KeyBindingStorage.Save(inputAsset);   // sauvegarde + prévient les autres scripts
                EndRebinding(wasEnabled);
            })
            .OnCancel(op => EndRebinding(wasEnabled))
            .Start();
    }

    // Si la nouvelle touche était déjà utilisée ailleurs, l'autre binding reçoit l'ancienne touche
    private void SwapDuplicates(string oldPath)
    {
        string newPath = action.bindings[bindingIndex].effectivePath;
        if (newPath == oldPath) return;

        foreach (InputAction other in action.actionMap.actions)
        {
            var bindings = other.bindings;
            for (int i = 0; i < bindings.Count; i++)
            {
                if (other == action && i == bindingIndex) continue;
                if (bindings[i].isComposite) continue;
                if (bindings[i].effectivePath != newPath) continue;

                other.ApplyBindingOverride(i, oldPath);
            }
        }
    }

    private void EndRebinding(bool reenable)
    {
        rebindOperation?.Dispose();
        rebindOperation = null;

        if (reenable) action.Enable();

        isBinding = false;
        RefreshText();
    }

    // Met à jour le texte avec le nom de la touche actuellement assignée
    public void RefreshText()
    {
        if (keyText != null) keyText.text = GetKeyString();
    }

    private string GetKeyString()
    {
        if (action == null || bindingIndex < 0) return "?";

        switch (action.bindings[bindingIndex].effectivePath)
        {
            case "<Mouse>/leftButton": return "LEFT CLICK";
            case "<Mouse>/rightButton": return "RIGHT CLICK";
            case "<Mouse>/middleButton": return "MIDDLE CLICK";
        }

        return action.GetBindingDisplayString(
            bindingIndex,
            InputBinding.DisplayStringOptions.DontIncludeInteractions);
    }

    // Trouve l'action et l'index du binding clavier/souris correspondant
    private void ResolveBinding()
    {
        if (inputAsset == null)
        {
            Debug.LogError($"{name} : InputActionAsset manquant.", this);
            return;
        }

        InputActionMap map = inputAsset.FindActionMap(actionMapName, true);
        action = map.FindAction(GetActionName(), true);
        bindingIndex = FindKeyboardMouseBindingIndex(action, GetCompositePart());

        if (bindingIndex < 0)
            Debug.LogWarning($"{name} : aucun binding clavier/souris trouvé pour {key}.", this);
    }

    private int FindKeyboardMouseBindingIndex(InputAction act, string compositePart)
    {
        for (int i = 0; i < act.bindings.Count; i++)
        {
            InputBinding b = act.bindings[i];

            if (b.isComposite) continue;

            // Pour Move : on ne garde que la partie voulue (up/down/left/right)
            if (compositePart != null)
            {
                if (!b.isPartOfComposite || b.name != compositePart) continue;
            }
            else if (b.isPartOfComposite) continue;

            // Clavier / souris uniquement (pas manette, tactile, XR...)
            // On teste le chemin d'origine (b.path) pour retrouver le même binding après un rebind
            if (!b.path.StartsWith("<Keyboard>") && !b.path.StartsWith("<Mouse>")) continue;

            // Pas les flèches
            if (b.path.EndsWith("Arrow")) continue;

            return i;
        }
        return -1;
    }

    private string GetActionName()
    {
        switch (key)
        {
            case Key.MoveForward:
            case Key.MoveBackward:
            case Key.MoveLeft:
            case Key.MoveRight: return "Move";
            case Key.Shoot: return "Attack";
            case Key.IronSights: return "Aim";
            case Key.Reload: return "Reload";
            case Key.DrawHolster: return "DrawHolster";
            case Key.CollectDeliver: return "Interact";
            case Key.MountDesmount: return "Mount/Dismount";
            case Key.Pause: return "Pause";
            case Key.DisplayQuest: return "DisplayQuest";
            case Key.Drop: return "Drop";
            case Key.Sprint: return "Sprint";
            case Key.Crouch: return "Crouch";
            default: return "";
        }
    }

    // Nom de la partie du composite "Move" (null si l'action n'est pas un composite)
    private string GetCompositePart()
    {
        switch (key)
        {
            case Key.MoveForward: return "up";
            case Key.MoveBackward: return "down";
            case Key.MoveLeft: return "left";
            case Key.MoveRight: return "right";
            default: return null;
        }
    }
}