// MiniPacmanTags.cs
//
// A .unitypackage can't carry tags, so this adds the three tags the Mini Pacman
// starter uses (Pellet, Goal, Ghost) to Tags and Layers when the package is
// imported. It never removes or renames a tag you already have.
// You can delete this file once the three tags are in your project.

using System.Linq;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class MiniPacmanTags
{
    static readonly string[] Needed = { "Pellet", "Goal", "Ghost" };

    static MiniPacmanTags()
    {
        var have = UnityEditorInternal.InternalEditorUtility.tags;
        var missing = Needed.Where(t => !have.Contains(t)).ToArray();
        if (missing.Length == 0) return;

        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tagManager.FindProperty("tags");
        foreach (string tag in missing)
        {
            tags.InsertArrayElementAtIndex(tags.arraySize);
            tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        }
        tagManager.ApplyModifiedPropertiesWithoutUndo();
        Debug.Log("Mini Pacman added the tags " + string.Join(", ", missing) + " to Tags and Layers.");
    }
}
