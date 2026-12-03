using UnityEngine;

[ExecuteAlways]
public class MeshBoundsVisualizer : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        // Get local bounds
        Bounds bounds = mf.sharedMesh.bounds;

        // Convert to world space
        Matrix4x4 localToWorld = transform.localToWorldMatrix;
        Vector3 worldCenter = localToWorld.MultiplyPoint3x4(bounds.center);
        Vector3 worldSize = Vector3.Scale(bounds.size, transform.lossyScale);

        // Draw bounds wireframe
        Gizmos.color = Color.yellow;
        Gizmos.matrix = localToWorld;
        Gizmos.DrawWireCube(bounds.center, bounds.size);

        // Reset matrix for the point
        Gizmos.matrix = Matrix4x4.identity;

        // Draw center point
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(worldCenter, 0.05f);
    }
}
