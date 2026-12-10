using UnityEngine;

public class Leave : MonoBehaviour
{
    
    public void OnClick()
    {
#if UNITY_EDITOR
        // Ferme le mode Play dans l'éditeur Unity
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Ferme l'application compilée
        Application.Quit();
#endif
    }
}
