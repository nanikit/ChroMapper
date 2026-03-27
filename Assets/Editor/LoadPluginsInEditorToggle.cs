using UnityEditor;

internal static class LoadPluginsInEditorToggle
{
    private const string menuPath = "Edit/CM: Load Plugins in Editor";

    [MenuItem(menuPath, false)]
    private static void Toggle() =>
        EditorPrefs.SetBool(PluginLoader.loadPluginsInEditorPrefKey,
            !EditorPrefs.GetBool(PluginLoader.loadPluginsInEditorPrefKey, PluginLoader.loadPluginsInEditorDefault));

    [MenuItem(menuPath, true)]
    private static bool ToggleValidate()
    {
        Menu.SetChecked(menuPath,
            EditorPrefs.GetBool(PluginLoader.loadPluginsInEditorPrefKey, PluginLoader.loadPluginsInEditorDefault));
        return true;
    }
}
