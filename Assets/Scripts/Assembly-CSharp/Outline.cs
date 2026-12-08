// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

public class Outline : MonoBehaviour
{
    public enum Mode
    {
        OutlineAll,
        OutlineVisible,
        OutlineHidden,
        OutlineAndSilhouette,
        SilhouetteOnly
    }

    [Serializable]
    public class ListVector3
    {
        public List<Vector3> data;
    }

    private static readonly HashSet<Mesh> registeredMeshes = new HashSet<Mesh>();
    private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
    private static readonly int ZTestId = Shader.PropertyToID("_ZTest");

    [SerializeField]
    private Mode outlineMode;

    [SerializeField]
    private Color outlineColor = new Color(1f, 1f, 1f, 1f);

    [SerializeField]
    private float outlineWidth = 2f;

    [SerializeField]
    [Tooltip("Precompute enabled: Per-vertex calculations are performed in the editor and serialized with the object. Precompute disabled: Per-vertex calculations are performed at runtime in Awake(). This may cause a pause for large meshes.")]
    private bool precomputeOutline;

    [SerializeField]
    private List<Mesh> bakeKeys = new List<Mesh>();

    [SerializeField]
    private List<ListVector3> bakeValues = new List<ListVector3>();

    private Renderer[] renderers;
    private Material outlineMaskMaterial;
    private Material outlineFillMaterial;
    private bool needsUpdate;
    private readonly List<Material> _materialBuffer = new List<Material>(8);

    public Mode OutlineMode
    {
        get => outlineMode;
        set
        {
            outlineMode = value;
            needsUpdate = true;
        }
    }

    public Color OutlineColor
    {
        get => outlineColor;
        set
        {
            outlineColor = value;
            needsUpdate = true;
        }
    }

    public float OutlineWidth
    {
        get => outlineWidth;
        set
        {
            outlineWidth = value;
            needsUpdate = true;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticData()
    {
        registeredMeshes.Clear();
    }

    private void Awake()
    {
        InitIfNeeded();
        LoadSmoothNormals();
        needsUpdate = true;
    }

    private void InitIfNeeded()
    {
        if (renderers == null || renderers.Length == 0)
        {
            renderers = GetComponentsInChildren<Renderer>(true);
        }

        if (outlineMaskMaterial == null)
        {
            Material maskMat = Resources.Load<Material>("Materials/OutlineMask");
            if (maskMat != null)
            {
                outlineMaskMaterial = Instantiate(maskMat);
                outlineMaskMaterial.name = "OutlineMask (Instance)";
            }
        }

        if (outlineFillMaterial == null)
        {
            Material fillMat = Resources.Load<Material>("Materials/OutlineFill");
            if (fillMat != null)
            {
                outlineFillMaterial = Instantiate(fillMat);
                outlineFillMaterial.name = "OutlineFill (Instance)";
            }
        }
    }

    private void Bake()
    {
        HashSet<Mesh> set = new HashSet<Mesh>();
        foreach (MeshFilter meshFilter in GetComponentsInChildren<MeshFilter>())
        {
            if (meshFilter.sharedMesh != null && set.Add(meshFilter.sharedMesh))
            {
                bakeKeys.Add(meshFilter.sharedMesh);
                bakeValues.Add(new ListVector3 { data = SmoothNormals(meshFilter.sharedMesh) });
            }
        }
    }

    private void CombineSubmeshes(Mesh mesh, Material[] materials)
    {
        if (mesh == null || materials == null || !mesh.isReadable)
        {
            return;
        }

        if (mesh.subMeshCount == 1 || mesh.subMeshCount > materials.Length)
        {
            return;
        }

        mesh.subMeshCount++;
        mesh.SetTriangles(mesh.triangles, mesh.subMeshCount - 1);
    }

    private void LoadSmoothNormals()
    {
        foreach (MeshFilter meshFilter in GetComponentsInChildren<MeshFilter>())
        {
            Mesh mesh = meshFilter.sharedMesh;
            if (mesh == null) continue;

            if (registeredMeshes.Add(mesh))
            {
                int index = bakeKeys.IndexOf(mesh);
                List<Vector3> smoothNormals = (index >= 0 && index < bakeValues.Count)
                    ? bakeValues[index].data
                    : SmoothNormals(mesh);

                if (mesh.isReadable && smoothNormals != null && smoothNormals.Count == mesh.vertexCount)
                {
                    mesh.SetUVs(3, smoothNormals);
                }

                Renderer r = meshFilter.GetComponent<Renderer>();
                if (r != null)
                {
                    CombineSubmeshes(mesh, r.sharedMaterials);
                }
            }
        }

        foreach (SkinnedMeshRenderer smr in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            Mesh mesh = smr.sharedMesh;
            if (mesh == null) continue;

            if (registeredMeshes.Add(mesh))
            {
                if (mesh.isReadable)
                {
                    mesh.uv4 = new Vector2[mesh.vertexCount];
                }
                CombineSubmeshes(mesh, smr.sharedMaterials);
            }
        }
    }

    private void OnDestroy()
    {
        if (outlineMaskMaterial != null) Destroy(outlineMaskMaterial);
        if (outlineFillMaterial != null) Destroy(outlineFillMaterial);
    }

    private void OnDisable()
    {
        if (renderers == null || renderers.Length == 0)
        {
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];
            if (r == null) continue;

            _materialBuffer.Clear();
            r.GetSharedMaterials(_materialBuffer);

            bool changed = false;
            if (outlineMaskMaterial != null)
            {
                changed |= _materialBuffer.Remove(outlineMaskMaterial);
            }
            if (outlineFillMaterial != null)
            {
                changed |= _materialBuffer.Remove(outlineFillMaterial);
            }

            if (changed)
            {
                r.sharedMaterials = _materialBuffer.ToArray();
            }
        }
    }

    private void OnEnable()
    {
        InitIfNeeded();

        if (renderers == null || outlineMaskMaterial == null || outlineFillMaterial == null)
        {
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer r = renderers[i];
            if (r == null) continue;

            string goName = r.gameObject.name;
            if (goName == "RainbowGlowRegular(Clone)" || goName == "RainbowGlowExpand(Clone)")
            {
                continue;
            }

            _materialBuffer.Clear();
            r.GetSharedMaterials(_materialBuffer);

            bool changed = false;
            if (!_materialBuffer.Contains(outlineMaskMaterial))
            {
                _materialBuffer.Add(outlineMaskMaterial);
                changed = true;
            }
            if (!_materialBuffer.Contains(outlineFillMaterial))
            {
                _materialBuffer.Add(outlineFillMaterial);
                changed = true;
            }

            if (changed)
            {
                r.sharedMaterials = _materialBuffer.ToArray();
            }
        }

        needsUpdate = true;
    }

    private void OnValidate()
    {
        needsUpdate = true;

        if (!precomputeOutline && bakeKeys.Count != 0 || bakeKeys.Count != bakeValues.Count)
        {
            bakeKeys.Clear();
            bakeValues.Clear();
        }

        if (precomputeOutline && bakeKeys.Count == 0)
        {
            Bake();
        }
    }

    private List<Vector3> SmoothNormals(Mesh mesh)
    {
        if (mesh == null || !mesh.isReadable)
        {
            return new List<Vector3>();
        }

        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        int count = vertices.Length;
        List<Vector3> smoothNormals = new List<Vector3>(normals);

        if (normals.Length != count)
        {
            return smoothNormals;
        }

        Dictionary<Vector3, Vector3> normalSums = new Dictionary<Vector3, Vector3>(count);
        Dictionary<Vector3, int> vertexCounts = new Dictionary<Vector3, int>(count);

        for (int i = 0; i < count; i++)
        {
            Vector3 v = vertices[i];
            if (normalSums.TryGetValue(v, out Vector3 sum))
            {
                normalSums[v] = sum + normals[i];
                vertexCounts[v]++;
            }
            else
            {
                normalSums[v] = normals[i];
                vertexCounts[v] = 1;
            }
        }

        for (int i = 0; i < count; i++)
        {
            Vector3 v = vertices[i];
            if (vertexCounts[v] > 1)
            {
                smoothNormals[i] = normalSums[v].normalized;
            }
        }

        return smoothNormals;
    }

    private void Update()
    {
        if (needsUpdate)
        {
            needsUpdate = false;
            UpdateMaterialProperties();
        }
    }

    private void UpdateMaterialProperties()
    {
        if (outlineFillMaterial == null || outlineMaskMaterial == null)
        {
            return;
        }

        outlineFillMaterial.SetColor(OutlineColorId, outlineColor);

        switch (outlineMode)
        {
            case Mode.OutlineAll:
                outlineMaskMaterial.SetFloat(ZTestId, 8.0f);
                outlineFillMaterial.SetFloat(ZTestId, 8.0f);
                outlineFillMaterial.SetFloat(OutlineWidthId, outlineWidth);
                break;
            case Mode.OutlineVisible:
                outlineMaskMaterial.SetFloat(ZTestId, 8.0f);
                outlineFillMaterial.SetFloat(ZTestId, 4.0f);
                outlineFillMaterial.SetFloat(OutlineWidthId, outlineWidth);
                break;
            case Mode.OutlineHidden:
                outlineMaskMaterial.SetFloat(ZTestId, 8.0f);
                outlineFillMaterial.SetFloat(ZTestId, 5.0f);
                outlineFillMaterial.SetFloat(OutlineWidthId, outlineWidth);
                break;
            case Mode.OutlineAndSilhouette:
                outlineMaskMaterial.SetFloat(ZTestId, 4.0f);
                outlineFillMaterial.SetFloat(ZTestId, 8.0f);
                outlineFillMaterial.SetFloat(OutlineWidthId, outlineWidth);
                break;
            case Mode.SilhouetteOnly:
                outlineMaskMaterial.SetFloat(ZTestId, 4.0f);
                outlineFillMaterial.SetFloat(ZTestId, 5.0f);
                outlineFillMaterial.SetFloat(OutlineWidthId, 0.0f);
                break;
        }
    }
}