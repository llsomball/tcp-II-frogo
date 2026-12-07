using UnityEngine;

public class AreaOutline : MonoBehaviour
{
    void Start()
    {
        // Desativa o Line Renderer antigo
        LineRenderer[] antigos = GetComponents<LineRenderer>();

        foreach (LineRenderer lr in antigos)
            lr.enabled = false;

        Vector3[] cantos =
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f)
        };

        int[,] bordas =
        {
            {0,1}, {1,2}, {2,3}, {3,0},
            {4,5}, {5,6}, {6,7}, {7,4},
            {0,4}, {1,5}, {2,6}, {3,7}
        };

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        Material material = new Material(shader);
        material.color = Color.red;

        for (int i = 0; i < 12; i++)
        {
            GameObject objeto = new GameObject("Borda_" + i);
            objeto.transform.SetParent(transform, false);

            LineRenderer linha = objeto.AddComponent<LineRenderer>();

            linha.useWorldSpace = false;
            linha.positionCount = 2;
            linha.startWidth = 0.03f;
            linha.endWidth = 0.03f;
            linha.startColor = Color.red;
            linha.endColor = Color.red;
            linha.sharedMaterial = material;

            linha.SetPosition(0, cantos[bordas[i, 0]]);
            linha.SetPosition(1, cantos[bordas[i, 1]]);
        }
    }
}