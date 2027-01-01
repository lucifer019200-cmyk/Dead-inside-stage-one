using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Non-destructive structural audit for the two DEAD INSIDE character builds.
/// It reports what exists in the currently open scene; it does not modify scenes,
/// create substitute geometry, or claim that procedural meshes are final rigged assets.
/// </summary>
public static class DICharacterQualityAudit
{
    static readonly string[] SharedParts =
    {
        "Human head", "Black hair", "Chest Plate Center",
        "Left Arm Pivot", "Right Arm Pivot",
        "Left Leg Pivot", "Right Leg Pivot",
        "Scarf Tail Left", "Scarf Tail Right",
        "Back Coat Left Tail", "Back Coat Right Tail"
    };

    [MenuItem("DEAD INSIDE/CHARACTERS/Audit Character Models")]
    public static void AuditOpenScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            Debug.LogError("[DEAD INSIDE] No loaded scene to audit.");
            return;
        }

        StringBuilder report = new StringBuilder();
        report.AppendLine("DEAD INSIDE — CHARACTER STRUCTURE AUDIT");
        report.AppendLine("Scene: " + scene.path);
        report.AppendLine("This is a structural check, not a visual or gameplay test.");

        int found = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            AuditHierarchy(root.transform, report, ref found);
        }

        if (found == 0)
            report.AppendLine("RESULT: No Castiel/Kayan character roots found in the open scene.");

        Debug.Log(report.ToString());
    }

    static void AuditHierarchy(Transform node, StringBuilder report, ref int found)
    {
        string n = node.name.ToUpperInvariant();
        bool isCastiel = n.StartsWith("CASTIEL") || n.Contains("PREVIEW - CASTIEL");
        bool isKayan = n.StartsWith("KAYAN") || n.Contains("PREVIEW - KAYAN");

        if (isCastiel || isKayan)
        {
            found++;
            AuditCharacter(node, isCastiel ? "CASTIEL" : "KAYAN", report);
        }

        for (int i = 0; i < node.childCount; i++)
            AuditHierarchy(node.GetChild(i), report, ref found);
    }

    static void AuditCharacter(Transform root, string label, StringBuilder report)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        MeshFilter[] meshes = root.GetComponentsInChildren<MeshFilter>(true);
        DIProceduralAnimation animation = root.GetComponent<DIProceduralAnimation>();
        DIPlayer player = root.GetComponent<DIPlayer>();
        DIAICompanion companion = root.GetComponent<DIAICompanion>();

        int present = 0;
        StringBuilder missing = new StringBuilder();
        for (int i = 0; i < SharedParts.Length; i++)
        {
            if (root.Find(SharedParts[i]) != null)
                present++;
            else
                missing.Append(SharedParts[i]).Append("; ");
        }

        bool hasSword = FindDescendant(root, label == "CASTIEL"
            ? "Castiel - Iron Greatsword" : "Kayan - Fallen Sword") != null;
        Transform headMeshTransform = FindDescendant(root, "Head Mesh");
        MeshFilter headMeshFilter = headMeshTransform ? headMeshTransform.GetComponent<MeshFilter>() : null;
        bool hasSculptedHead = headMeshFilter && headMeshFilter.sharedMesh &&
            headMeshFilter.sharedMesh.name.Contains("Sculpted Low Poly Mesh");
        bool hasRole = label == "CASTIEL" ? player != null : companion != null;

        report.AppendLine();
        report.AppendLine(label + " — " + root.name);
        report.AppendLine("  Renderers: " + renderers.Length);
        report.AppendLine("  Mesh filters: " + meshes.Length);
        report.AppendLine("  Expected structural parts: " + present + "/" + SharedParts.Length);
        report.AppendLine("  Procedural animation component: " + (animation ? "present" : "MISSING"));
        report.AppendLine("  Gameplay role component: " + (hasRole ? "present" : "not present (may be a menu preview)"));
        report.AppendLine("  Character sword: " + (hasSword ? "present" : "MISSING"));
        report.AppendLine("  Sculpted low-poly head mesh: " + (hasSculptedHead ? "present" : "MISSING"));

        if (missing.Length > 0)
            report.AppendLine("  Missing parts: " + missing);

        if (renderers.Length < 20)
            report.AppendLine("  NOTE: Low renderer count; inspect whether the full character assembly was generated.");

        report.AppendLine("  Asset status: procedural scene geometry; this audit does not certify a skinned/rigged production model.");
    }

    static Transform FindDescendant(Transform root, string exactName)
    {
        if (root.name == exactName) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform result = FindDescendant(root.GetChild(i), exactName);
            if (result) return result;
        }
        return null;
    }
}
