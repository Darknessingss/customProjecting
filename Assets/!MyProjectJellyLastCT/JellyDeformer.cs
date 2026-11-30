using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class JellyDeformer : MonoBehaviour
{
    [SerializeField] private Transform boneCenter;
    [SerializeField] private Transform boneTop;
    [SerializeField] private Transform boneBottom;
    [SerializeField] private Transform boneLeft;
    [SerializeField] private Transform boneRight;

    [SerializeField] private float springStiffness = 1f;
    [SerializeField] private float springDamper = 5f;

    private Mesh mesh;
    private Vector3[] originalVertices;
    private Vector3[] deformedVertices;
    private SpringJoint[] joints;

    private void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        originalVertices = mesh.vertices;
        deformedVertices = new Vector3[originalVertices.Length];
        joints = GetComponentsInChildren<SpringJoint>();
        ApplySettings();
    }

    private void Update()
    {
        DeformMesh();
    }

    private void DeformMesh()
    {
        Vector3 centerPos = transform.InverseTransformPoint(boneCenter.position);
        Vector3 topPos = transform.InverseTransformPoint(boneTop.position);
        Vector3 bottomPos = transform.InverseTransformPoint(boneBottom.position);
        Vector3 leftPos = transform.InverseTransformPoint(boneLeft.position);
        Vector3 rightPos = transform.InverseTransformPoint(boneRight.position);

        for (int index = 0; index < originalVertices.Length; index++)
        {
            Vector3 Vertical = originalVertices[index];
            Vector3 deformed = centerPos;

            if (Vertical.y > 0) deformed += (topPos - centerPos) * (Vertical.y / 0.6f);
            if (Vertical.y < 0) deformed += (bottomPos - centerPos) * (-Vertical.y / 0.6f);
            if (Vertical.x > 0) deformed += (rightPos - centerPos) * (Vertical.x / 0.6f);
            if (Vertical.x < 0) deformed += (leftPos - centerPos) * (-Vertical.x / 0.6f);

            deformed.z = Vertical.z;

            deformedVertices[index] = deformed;
        }

        mesh.vertices = deformedVertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    private void ApplySettings()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        foreach (var joint in joints)
        {
            joint.spring = springStiffness;
            joint.damper = springDamper;
        }
    }

    private void OnValidate()
    {
        if (Application.isPlaying)
        {
            if (joints == null || joints.Length == 0)
                joints = GetComponentsInChildren<SpringJoint>();
            ApplySettings();
        }
    }
}