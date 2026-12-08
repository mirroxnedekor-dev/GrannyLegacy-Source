// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class ExtraTrapsLogic : MonoBehaviour
{
    public GameObject Robot;
    public GameObject Traps;
    public AnimatedStuff LockerGarage;
    public MeshCollider MCPlayHouse;
    public GameObject SpiderCellarTrigger;
    public GameObject CanScrew;
    public GameObject Screwdriver;
    public PickRay PickRay;
    public GameObject PlayHouseBackHideOut;
    public GameObject BarrelsHideOut;
    public GameObject[] ItemSoundTriggers;
    public GasExplosion GECoffin1;
    public GasExplosion GECoffin2;
    public GameObject MomPlace;

    private void Start()
    {
        StartCoroutine(StartFunction());
        PlayerPrefs.GetInt("MoreTraps");
        if (PlayerPrefs.GetInt("GlitchesAndShit") == 1)
        {
            PickRay.RaycastCheckItemDis = 0f;
            SpiderCellarTrigger.SetActive(true);
            MCPlayHouse.enabled = false;
            LockerGarage.IfLockKyl = false;
            PlayHouseBackHideOut.SetActive(false);
            BarrelsHideOut.SetActive(false);
            CanScrew.layer = LayerMask.NameToLayer("Default");
            Screwdriver.layer = LayerMask.NameToLayer("Item");
            GECoffin1.RadiusImpact = 4f;
            GECoffin2.RadiusImpact = 4f;
            MomPlace.tag = "golv";
            for (int i = 0; i < ItemSoundTriggers.Length; i++)
            {
                ItemSoundTriggers[i].SetActive(false);
            }
        }
    }

    private IEnumerator StartFunction()
    {
        yield return new WaitForSeconds(22f);
        PlayerPrefs.GetInt("MoreTraps");
    }
}