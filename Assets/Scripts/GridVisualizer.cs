using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GridVisualizer : MonoBehaviour
{
    [Header("Connections")]
    public GridManager gridManager;

    [Header("Line Settings")]
    public Color gridColor = new Color(1f, 1f, 1f, 0.2f); // %20 opacity white

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    private void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();

        if (gridManager == null)
        {
            Debug.LogError("GridManager reference missing!");
            return;
        }

        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        GenerateGridMesh();
        SetupMaterial();
    }

    private void GenerateGridMesh()
    {
        int width = gridManager.width;
        int height = gridManager.height;

        float cellSize = gridManager.cellSize;

        float offsetX = (width * cellSize) / 2f;
        float offsetY = (height * cellSize) / 2f;

        int verticalLinesCount = width + 1;
        int horizontalLinesCount = height + 1;
        int totalVertices = (verticalLinesCount * 2) + (horizontalLinesCount * 2);

        Vector3[] vertices = new Vector3[totalVertices];
        int[] indices = new int[totalVertices];
        int vertexIndex = 0;

        // 1. Columns
        for (int x = 0; x <= width; x++)
        {
            float currentX = (x * cellSize) - offsetX;

            Vector3 start = new Vector3(currentX, -offsetY, 0f);
            Vector3 end = new Vector3(currentX, (height * cellSize) - offsetY, 0f);

            vertices[vertexIndex] = start;
            indices[vertexIndex] = vertexIndex;
            vertexIndex++;

            vertices[vertexIndex] = end;
            indices[vertexIndex] = vertexIndex;
            vertexIndex++;
        }

        // 2. Rows
        for (int y = 0; y <= height; y++)
        {
            float currentY = (y * cellSize) - offsetY;

            Vector3 start = new Vector3(-offsetX, currentY, 0f);
            Vector3 end = new Vector3((width * cellSize) - offsetX, currentY, 0f);

            vertices[vertexIndex] = start;
            indices[vertexIndex] = vertexIndex;
            vertexIndex++;

            vertices[vertexIndex] = end;
            indices[vertexIndex] = vertexIndex;
            vertexIndex++;
        }

        Mesh gridMesh = new Mesh();
        gridMesh.name = "Centered_Grid_Mesh";
        gridMesh.vertices = vertices;
        gridMesh.SetIndices(indices, MeshTopology.Lines, 0);

        meshFilter.mesh = gridMesh;
    }

    private void SetupMaterial()
    {
        Shader unlitShader = Shader.Find("Sprites/Default");
        if (unlitShader == null) unlitShader = Shader.Find("UI/Default");

        Material mat = new Material(unlitShader);
        mat.color = gridColor;

        meshRenderer.material = mat;
        meshRenderer.sortingOrder = -10;
    }
}