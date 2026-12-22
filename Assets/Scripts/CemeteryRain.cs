using UnityEngine;
using UnityEngine.UI;

public class CemeteryRain : MaskableGraphic
{
    private void Update()
    {
        if (Time.deltaTime > 0f)
            SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect rect = rectTransform.rect;
        for (int i = 0; i < 190; i++)
        {
            float depth = Mathf.Repeat(i * 0.618f, 1f);
            float fall = Time.time * (540f + depth * 680f);
            float x = Mathf.Repeat(i * 287.5f - fall * 0.14f, rect.width) + rect.xMin;
            float y = rect.yMax - Mathf.Repeat(i * 167f + fall, rect.height);
            float length = 12f + depth * 29f;
            Vector3 head = new Vector3(x, y, 0);
            Vector3 tail = head + new Vector3(length * 0.14f, length, 0);
            Vector3 width = Vector3.right * (0.8f + depth);
            Color32 tint = new Color(0.76f, 0.82f, 1f, 0.12f + depth * 0.31f);
            int k = mesh.currentVertCount;
            mesh.AddVert(head, tint, Vector2.zero);
            mesh.AddVert(head + width, tint, Vector2.zero);
            mesh.AddVert(tail + width, Color.clear, Vector2.zero);
            mesh.AddVert(tail, Color.clear, Vector2.zero);
            mesh.AddTriangle(k, k + 1, k + 2);
            mesh.AddTriangle(k, k + 2, k + 3);
        }
    }
}
