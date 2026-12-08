using UnityEngine;

public class TargetArrowIndicator : MonoBehaviour
{
    public enum ArrowStage { None, Rat, Door }
    public static ArrowStage currentStage = ArrowStage.None;

    public ArrowStage showAtStage = ArrowStage.Rat;

    public float heightOffset = 1.1f;
    public float arrowScale = 0.35f;
    public Color arrowColor = new Color(1f, 0.12f, 0.12f, 1f);

    public float bobSpeed = 3.5f;
    public float bobHeight = 0.15f;
    public float rotateSpeed = 120f;

    GameObject arrowObj;

    void Start()
    {
        CreateRedArrow();
    }

    void CreateRedArrow()
    {
        arrowObj = new GameObject("TargetArrow_Visual");

        GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shaft.transform.SetParent(arrowObj.transform);
        shaft.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        shaft.transform.localScale = new Vector3(0.28f, 0.65f, 0.28f);
        Destroy(shaft.GetComponent<Collider>());

        GameObject head = new GameObject("ArrowHead");
        head.transform.SetParent(arrowObj.transform);
        head.transform.localPosition = Vector3.zero;

        MeshFilter mf = head.AddComponent<MeshFilter>();
        MeshRenderer mr = head.AddComponent<MeshRenderer>();
        mf.mesh = BuildDownwardPyramidMesh();

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Standard");

        Material redMat = new Material(shader);
        redMat.color = arrowColor;
        if (redMat.HasProperty("_BaseColor"))
        {
            redMat.SetColor("_BaseColor", arrowColor);
        }

        shaft.GetComponent<MeshRenderer>().material = redMat;
        mr.material = redMat;

        arrowObj.transform.localScale = Vector3.one * arrowScale;
        arrowObj.SetActive(currentStage == showAtStage); 
    }

    void LateUpdate()
    {
        if (arrowObj == null) return;

        bool shouldShow = (currentStage == showAtStage);
        if (arrowObj.activeSelf != shouldShow)
        {
            arrowObj.SetActive(shouldShow);
        }

        if (!shouldShow) return;

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        arrowObj.transform.position = transform.position + Vector3.up * (heightOffset + bob);
        arrowObj.transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }

    void OnDisable()
    {
        if (arrowObj != null) arrowObj.SetActive(false);
    }

    void OnEnable()
    {
        if (arrowObj != null) arrowObj.SetActive(currentStage == showAtStage);
    }

    void OnDestroy()
    {
        if (arrowObj != null) Destroy(arrowObj);
    }

    Mesh BuildDownwardPyramidMesh()
    {
        Mesh mesh = new Mesh();

        Vector3 topFL = new Vector3(-0.45f, 0.2f, 0.45f);
        Vector3 topFR = new Vector3(0.45f, 0.2f, 0.45f);
        Vector3 topBR = new Vector3(0.45f, 0.2f, -0.45f);
        Vector3 topBL = new Vector3(-0.45f, 0.2f, -0.45f);
        Vector3 tip = new Vector3(0f, -0.55f, 0f);

        mesh.vertices = new Vector3[]
        {
            topFL, topFR, topBR, topBL,
            topFL, topFR, tip,
            topFR, topBR, tip,
            topBR, topBL, tip,
            topBL, topFL, tip
        };

        mesh.triangles = new int[]
        {
            0, 2, 1, 0, 3, 2,
            4, 5, 6,
            7, 8, 9,
            10, 11, 12,
            13, 14, 15
        };

        mesh.RecalculateNormals();
        return mesh;
    }
}