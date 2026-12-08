// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class FlashLightManager : MonoBehaviour
{
    public bool FlashLightIsActive;
    public GameObject[] AllFlashLights;
    public GameObject TableFlashlight;
    public GameObject InHandFlashLight;
    public bool OverrideAmbient = true;
    public Color AmbColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    public float AmbIntensity = 1f;
    public bool DisReflectProbes;
    public Renderer[] SMRGranny;
    public Material SwitchRealTimeGranny;
    public GameObject FlashlightPrefab;
    public Transform DropPoint;
    public MeshFilter CarModel;
    public MeshFilter CarTrunk;
    public MeshFilter CarTailgate;
    public Mesh CarModelHD;
    public Mesh CarTrunkHD;
    public Mesh CarTailgateHD;

    public void DisableFlashlightStatus()
    {
        InHandFlashLight.SetActive(false);
        GameObject gameObject = Instantiate(FlashlightPrefab, DropPoint.position, DropPoint.rotation);
        gameObject.GetComponent<Rigidbody>().AddForce(gameObject.transform.forward * 6f, ForceMode.Impulse);
        StartCoroutine(WaitingFlashBackOnTable());
    }

    public void SetUpFlashLightMode()
    {
        FlashLightIsActive = true;
        TableFlashlight.SetActive(true);
        InHandFlashLight.SetActive(false);
        foreach (GameObject gameObject in AllFlashLights)
        {
            gameObject.SetActive(true);
        }
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("FlashLightIsOn") == 1)
        {
            LightmapSettings.lightmaps = new LightmapData[0];
            DynamicGI.UpdateEnvironment();
            if (OverrideAmbient)
            {
                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = AmbColor;
                RenderSettings.ambientIntensity = AmbIntensity;
            }
            if (DisReflectProbes)
            {
                foreach (ReflectionProbe reflectionProbe in FindObjectsOfType<ReflectionProbe>())
                {
                    reflectionProbe.enabled = false;
                }
            }
            FlashLightIsActive = true;
            TableFlashlight.SetActive(true);
            InHandFlashLight.SetActive(false);
            foreach (GameObject gameObject in AllFlashLights)
            {
                gameObject.SetActive(true);
            }
            foreach (Renderer renderer in SMRGranny)
            {
                renderer.sharedMaterial = SwitchRealTimeGranny;
            }
            CarModel.mesh = CarModelHD;
            CarTrunk.mesh = CarTrunkHD;
            CarTailgate.mesh = CarTailgateHD;
        }
    }

    private IEnumerator WaitingFlashBackOnTable()
    {
        yield return new WaitForSeconds(5.5f);
        TableFlashlight.SetActive(true);
    }
}