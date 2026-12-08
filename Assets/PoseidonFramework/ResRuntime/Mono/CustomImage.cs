using UnityEngine;
using UnityEngine.UI;

public class CustomImage : Image
{
    public Mesh newMesh;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        if (newMesh == null)
        {
            base.OnPopulateMesh(vh);
            return;
        }

        vh.Clear();

        var vertices = newMesh.vertices;
        var uvs = newMesh.uv;
        var triangles = newMesh.triangles;

        // 获取当前RectTransform的宽高
        Rect rect = GetPixelAdjustedRect();
        Vector2 size = new Vector2(rect.width, rect.height);

        // 计算Mesh的边界，以便进行缩放和定位
        Bounds bounds = newMesh.bounds;
        Vector3 meshSize = bounds.size;
        Vector3 meshCenter = bounds.center;

        // 将Mesh的顶点坐标转换到RectTransform的空间中
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 vertex = vertices[i];

            // 先将顶点移动到居中点，然后按比例缩放
            vertex -= meshCenter;
            vertex = Vector3.Scale(vertex, new Vector3(size.x / meshSize.x, size.y / meshSize.y, 1));

            vh.AddVert(vertex, color, uvs[i]);
        }

        for (int i = 0; i < triangles.Length; i += 3)
        {
            vh.AddTriangle(triangles[i], triangles[i + 1], triangles[i + 2]);
        }
    }
}