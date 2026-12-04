using UnityEditor;
using UnityEditorInternal;

[InitializeOnLoad]
public static class RefreshOnFocus
{
    static bool wasActive;

    static RefreshOnFocus()
    {
        // Primary: Unity's own focus event
        EditorApplication.focusChanged += OnFocusChanged;

        // Fallback: poll the app-active state in case the event doesn't fire
        wasActive = InternalEditorUtility.isApplicationActive;
        EditorApplication.update += () =>
        {
            bool active = InternalEditorUtility.isApplicationActive;
            if (active && !wasActive) Refresh();
            wasActive = active;
        };
    }

    static void OnFocusChanged(bool hasFocus)
    {
        if (hasFocus) Refresh();
    }

    static void Refresh()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        AssetDatabase.Refresh();
    }
}