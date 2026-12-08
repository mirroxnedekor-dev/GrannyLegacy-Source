// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.Rendering;

public class FlashlightLogic : MonoBehaviour
{
    public Renderer Render;
    public Color ColorMat;
    public Color SecondaryOptionalColor;
    public Shader ShaderOptional;
    public Material[] OriginalMaterials;
    public Texture[] OriginalTextures;
    public bool Whiteis = true;
    public bool CustomColor;
    public bool FullyDarkColorItUp = true;
    public float MetallicValue = 1f;
    public bool AlwaysStandard = true;
    public bool CastShadows = true;
    public bool GlossDown;
    public bool SecondaryMaterialColor;
    public bool DisableEmission;
    public bool CheckTheOriginal = true;
    public bool CutOut;

    private void Start()
    {
        if (Render == null)
        {
            if (GetComponent<Renderer>() != null)
            {
                Render = GetComponent<Renderer>();
            }
        }

        if (Render && PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            OriginalMaterials = Render.sharedMaterials;
            OriginalTextures = new Texture[OriginalMaterials.Length];
            for (int i = 0; i < OriginalMaterials.Length; i++)
            {
                if (OriginalMaterials[i] != null)
                {
                    OriginalTextures[i] = OriginalMaterials[i].mainTexture;
                }
            }
        }

        if (PlayerPrefs.GetInt("FlashLightIsOn") != 1)
        {
            Destroy(GetComponent<FlashlightLogic>());
            return;
        }

        foreach (Material material in Render.materials)
        {
            if (AlwaysStandard)
            {
                material.shader = Shader.Find("Standard");
            }
            else if (ShaderOptional != null)
            {
                material.shader = ShaderOptional;
            }

            if (CastShadows)
            {
                Render.shadowCastingMode = ShadowCastingMode.On;
                Render.receiveShadows = true;
            }

            if (FullyDarkColorItUp && !CustomColor)
            {
                material.color = new Color(0.47194356f, 0.47194356f, 0.47194356f, Render.material.color.a);
                material.SetFloat("_Metallic", MetallicValue);
                if (GlossDown)
                {
                    material.SetFloat("_Glossiness", 0f);
                }
            }
            else if (Whiteis && !FullyDarkColorItUp)
            {
                material.color = Color.white;
                if (GlossDown)
                {
                    material.SetFloat("_Glossiness", 0f);
                }
            }
            else if (CustomColor)
            {
                material.color = ColorMat;
                material.SetFloat("_Metallic", MetallicValue);
                if (GlossDown)
                {
                    material.SetFloat("_Glossiness", 0f);
                }
            }

            material.SetFloat("_BumpScale", 0f);
            if (CutOut)
            {
                material.SetFloat("_Mode", 1f);
                if (material.HasProperty("_Cutoff"))
                {
                    material.SetFloat("_Cutoff", 0.5f);
                }
                material.SetInt("_SrcBlend", 1);
                material.SetInt("_DstBlend", 0);
                material.SetInt("_ZWrite", 1);
                material.DisableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.EnableKeyword("_ALPHATEST_ON");
                material.renderQueue = 2450;
                material.SetOverrideTag("RenderType", "TransparentCutout");
            }
        }

        if (SecondaryMaterialColor)
        {
            Render.materials[0].color = SecondaryOptionalColor;
        }
    }

    private void Update()
    {
        if (CheckTheOriginal && Render && OriginalMaterials != null)
        {
            Material[] sharedMaterials = Render.sharedMaterials;
            bool flag = false;
            for (int i = 0; i < sharedMaterials.Length; i++)
            {
                if (sharedMaterials[i] != null && i < OriginalMaterials.Length && OriginalMaterials[i] != null)
                {
                    Texture mainTexture = OriginalMaterials[i].mainTexture;
                    if (sharedMaterials[i].mainTexture != mainTexture)
                    {
                        sharedMaterials[i].mainTexture = mainTexture;
                        flag = true;
                    }
                }
            }
            if (flag)
            {
                Render.sharedMaterials = sharedMaterials;
            }
        }
    }
}