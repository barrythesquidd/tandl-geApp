using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/Effects/Screen Space Gradient")]
public class UIGradient : BaseMeshEffect
{
    public Color topLeftColor = new Color(0.15f, 0.68f, 0.89f, 1f);     // Light blue
    public Color bottomRightColor = new Color(0.11f, 0.36f, 0.67f, 1f); // Dark blue

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive()) return;

        Canvas canvas = graphic.canvas;
        if (canvas == null) return;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        UIVertex vertex = new UIVertex();

        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vertex, i);

            // Convert each vertex to a 0-to-1 position across the entire Canvas
            Vector3 worldPos = transform.TransformPoint(vertex.position);
            Vector3 canvasLocalPos = canvasRect.InverseTransformPoint(worldPos);

            float normX = Mathf.InverseLerp(canvasRect.rect.xMin, canvasRect.rect.xMax, canvasLocalPos.x);
            float normY = Mathf.InverseLerp(canvasRect.rect.yMin, canvasRect.rect.yMax, canvasLocalPos.y);

            // Diagonal blend (0 = bottom-right, 1 = top-left)
            float t = ((1f - normX) + normY) * 0.5f;

            vertex.color *= Color.Lerp(bottomRightColor, topLeftColor, Mathf.Clamp01(t));
            vh.SetUIVertex(vertex, i);
        }
    }
}
