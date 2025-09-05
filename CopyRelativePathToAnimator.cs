#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Text;

public static class CopyRelativePathToAnimator
{
    [MenuItem("GameObject/Copy Relative Path to Animator", false, 0)]
    private static void CopyPath()
    {
        GameObject target = Selection.activeGameObject;
        if (target == null)
        {
            Debug.LogWarning("No GameObject selected.");
            return;
        }

        Animator animator = Selection.activeObject as Animator;
        if (animator == null)
        {
            animator = GameObject.FindObjectOfType<Animator>();
            if (animator == null)
            {
                Debug.LogWarning("No Animator found in the scene.");
                return;
            }
        }

        string path = GetRelativePath(animator.gameObject.transform, target.transform);
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogWarning("Selected object is not a child of the Animator.");
            return;
        }

        EditorGUIUtility.systemCopyBuffer = path;
        Debug.Log($"Copied relative path to clipboard: {path}");
    }

    [MenuItem("GameObject/Copy Relative Path to Animator", true)]
    private static bool ValidateCopyPath()
    {
        return Selection.activeGameObject != null;
    }

    private static string GetRelativePath(Transform root, Transform target)
    {
        if (!target.IsChildOf(root)) return null;

        StringBuilder sb = new StringBuilder();
        Transform current = target;
        while (current != null && current != root)
        {
            sb.Insert(0, "/" + current.name);
            current = current.parent;
        }
        return sb.Length > 0 ? sb.ToString().TrimStart('/') : "";
    }
}
#endif