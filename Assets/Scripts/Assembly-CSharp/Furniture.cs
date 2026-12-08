// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Furniture : MonoBehaviour
{
    public GameObject Table1;
    public Vector3 StartPosTable1;
    public Quaternion StartRotTable1;
    public GameObject Table2;
    public Vector3 StartPosTable2;
    public Quaternion StartRotTable2;
    public GameObject Lamp1;
    public Vector3 StartPosLamp1;
    public Quaternion StartRotLamp1;
    public GameObject Lamp2;
    public Vector3 StartPosLamp2;
    public Quaternion StartRotLamp2;
    public GameObject Lamp3;
    public Vector3 StartPosLamp3;
    public Quaternion StartRotLamp3;
    public GameObject CandleStick1;
    public Vector3 StartPosCandleStick1;
    public Quaternion StartRotCandleStick1;
    public GameObject CandleStick2;
    public Vector3 StartPosCandleStick2;
    public Quaternion StartRotCandleStick2;
    public GameObject CandleStick3;
    public Vector3 StartPosCandleStick3;
    public Quaternion StartRotCandleStick3;
    public GameObject Tavla1;
    public Vector3 StartPosTavla1;
    public Quaternion StartRotTavla1;
    public GameObject Tavla2;
    public Vector3 StartPosTavla2;
    public Quaternion StartRotTavla2;
    public GameObject Tavla3;
    public Vector3 StartPosTavla3;
    public Quaternion StartRotTavla3;
    public GameObject Tavla4;
    public Vector3 StartPosTavla4;
    public Quaternion StartRotTavla4;
    public GameObject Tavla5;
    public Vector3 StartPosTavla5;
    public Quaternion StartRotTavla5;
    public GameObject Tav1;
    public Vector3 StartPosTav1;
    public Quaternion StartRotTav1;
    public GameObject Tav2;
    public Vector3 StartPosTav2;
    public Quaternion StartRotTav2;
    public GameObject Tav3;
    public Vector3 StartPosTav3;
    public Quaternion StartRotTav3;
    public GameObject T1;
    public Vector3 StartPosT1;
    public Quaternion StartRotT1;
    public GameObject T2;
    public Vector3 StartPosT2;
    public Quaternion StartRotT2;
    public GameObject T3;
    public Vector3 StartPosT3;
    public Quaternion StartRotT3;
    public GameObject Galge;
    public Vector3 StartPosGalge;
    public Quaternion StartRotGalge;
    public GameObject Chair;
    public Vector3 StartPosChair;
    public Quaternion StartRotChair;
    public GameObject Door;
    public Vector3 StartPosDoor;
    public Quaternion StartRotDoor;
    public GameObject Box;
    public Vector3 StartPosBox;
    public Quaternion StartRotBox;
    public GameObject Ped;
    public Vector3 StartPosPed;
    public Quaternion StartRotPed;
    public GameObject Doll;
    public Vector3 StartPosDoll;
    public Quaternion StartRotDoll;
    public GameObject Can;
    public Vector3 StartPosCan;
    public Quaternion StartRotCan;
    public FurnitureUnit[] UnitsFurni;

    public void CleanUp()
    {
        Table1.transform.position = StartPosTable1;
        Table1.transform.rotation = StartRotTable1;
        Table1.layer = LayerMask.NameToLayer("Moves");
        Table1.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Table2.transform.position = StartPosTable2;
        Table2.transform.rotation = StartRotTable2;
        Table2.layer = LayerMask.NameToLayer("Moves");
        Table2.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Lamp1.transform.position = StartPosLamp1;
        Lamp1.transform.rotation = StartRotLamp1;
        Lamp1.layer = LayerMask.NameToLayer("Moves");
        Lamp1.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Lamp2.transform.position = StartPosLamp2;
        Lamp2.transform.rotation = StartRotLamp2;
        Lamp2.layer = LayerMask.NameToLayer("Moves");
        Lamp2.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Lamp3.transform.position = StartPosLamp3;
        Lamp3.transform.rotation = StartRotLamp3;
        Lamp3.layer = LayerMask.NameToLayer("Moves");
        Lamp3.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Doll.transform.position = StartPosDoll;
        Doll.transform.rotation = StartRotDoll;
        Doll.layer = LayerMask.NameToLayer("Moves");
        Doll.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Ped.transform.position = StartPosPed;
        Ped.transform.rotation = StartRotPed;
        Ped.layer = LayerMask.NameToLayer("Moves");
        Ped.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Box.transform.position = StartPosBox;
        Box.transform.rotation = StartRotBox;
        Box.layer = LayerMask.NameToLayer("Moves");
        Box.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Chair.transform.position = StartPosChair;
        Chair.transform.rotation = StartRotChair;
        Chair.layer = LayerMask.NameToLayer("Moves");
        Chair.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        CandleStick1.transform.position = StartPosCandleStick1;
        CandleStick1.transform.rotation = StartRotCandleStick1;
        CandleStick1.GetComponent<TriggerFall>().Fell = false;
        CandleStick1.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;
        CandleStick1.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        CandleStick2.transform.position = StartPosCandleStick2;
        CandleStick2.transform.rotation = StartRotCandleStick2;
        CandleStick2.GetComponent<TriggerFall>().Fell = false;
        CandleStick2.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        CandleStick3.transform.position = StartPosCandleStick3;
        CandleStick3.transform.rotation = StartRotCandleStick3;
        CandleStick3.GetComponent<TriggerFall>().Fell = false;
        CandleStick3.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        CandleStick2.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;
        CandleStick3.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Tavla1.transform.position = StartPosTavla1;
        Tavla1.transform.rotation = StartRotTavla1;
        Tavla1.GetComponent<TriggerFall>().Fell = false;
        Tavla1.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Tavla2.transform.position = StartPosTavla2;
        Tavla2.transform.rotation = StartRotTavla2;
        Tavla2.GetComponent<TriggerFall>().Fell = false;
        Tavla2.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Tavla3.transform.position = StartPosTavla3;
        Tavla3.transform.rotation = StartRotTavla3;
        Tavla3.GetComponent<TriggerFall>().Fell = false;
        Tavla3.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Tavla4.transform.position = StartPosTavla4;
        Tavla4.transform.rotation = StartRotTavla4;
        Tavla4.GetComponent<TriggerFall>().Fell = false;
        Tavla4.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Tavla5.transform.position = StartPosTavla5;
        Tavla5.transform.rotation = StartRotTavla5;
        Tavla5.GetComponent<TriggerFall>().Fell = false;
        Tavla5.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Tav1.transform.position = StartPosTav1;
        Tav1.transform.rotation = StartRotTav1;
        Tav1.GetComponent<TriggerFall>().Fell = false;
        Tav1.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Tav2.transform.position = StartPosTav2;
        Tav2.transform.rotation = StartRotTav2;
        Tav2.GetComponent<TriggerFall>().Fell = false;
        Tav2.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Tav3.transform.position = StartPosTav3;
        Tav3.transform.rotation = StartRotTav3;
        Tav3.GetComponent<TriggerFall>().Fell = false;
        Tav3.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        T1.transform.position = StartPosT1;
        T1.transform.rotation = StartRotT1;
        T1.GetComponent<TriggerFall>().Fell = false;
        T1.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        T2.transform.position = StartPosT2;
        T2.transform.rotation = StartRotT2;
        T2.GetComponent<TriggerFall>().Fell = false;
        T2.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        T3.transform.position = StartPosT3;
        T3.transform.rotation = StartRotT3;
        T3.GetComponent<TriggerFall>().Fell = false;
        T3.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;

        Galge.transform.position = StartPosGalge;
        Galge.transform.rotation = StartRotGalge;
        Galge.GetComponent<TriggerFall>().Fell = false;
        Galge.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;
        Galge.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        Can.transform.position = StartPosCan;
        Can.transform.rotation = StartRotCan;
        Can.GetComponent<TriggerFall>().Fell = false;
        Can.GetComponent<TriggerFall>().Rigidbody.isKinematic = true;
        Can.GetComponentInChildren<SoundTrigger>().TimesDropped = 0f;

        for (int i = 0; i < UnitsFurni.Length; i++)
        {
            UnitsFurni[i].CleanUpFurniture();
        }
    }

    private void Start()
    {
        StartPosTable1 = Table1.transform.position;
        StartRotTable1 = Table1.transform.rotation;

        StartPosTable2 = Table2.transform.position;
        StartRotTable2 = Table2.transform.rotation;

        StartPosLamp1 = Lamp1.transform.position;
        StartRotLamp1 = Lamp1.transform.rotation;

        StartPosLamp2 = Lamp2.transform.position;
        StartRotLamp2 = Lamp2.transform.rotation;

        StartPosLamp3 = Lamp3.transform.position;
        StartRotLamp3 = Lamp3.transform.rotation;

        StartPosCandleStick1 = CandleStick1.transform.position;
        StartRotCandleStick1 = CandleStick1.transform.rotation;

        StartPosCandleStick2 = CandleStick2.transform.position;
        StartRotCandleStick2 = CandleStick2.transform.rotation;

        StartPosCandleStick3 = CandleStick3.transform.position;
        StartRotCandleStick3 = CandleStick3.transform.rotation;

        StartPosTavla1 = Tavla1.transform.position;
        StartRotTavla1 = Tavla1.transform.rotation;

        StartPosTavla2 = Tavla2.transform.position;
        StartRotTavla2 = Tavla2.transform.rotation;

        StartPosTavla3 = Tavla3.transform.position;
        StartRotTavla3 = Tavla3.transform.rotation;

        StartPosTavla4 = Tavla4.transform.position;
        StartRotTavla4 = Tavla4.transform.rotation;

        StartPosTavla5 = Tavla5.transform.position;
        StartRotTavla5 = Tavla5.transform.rotation;

        StartPosTav1 = Tav1.transform.position;
        StartRotTav1 = Tav1.transform.rotation;

        StartPosTav2 = Tav2.transform.position;
        StartRotTav2 = Tav2.transform.rotation;

        StartPosTav3 = Tav3.transform.position;
        StartRotTav3 = Tav3.transform.rotation;

        StartPosT1 = T1.transform.position;
        StartRotT1 = T1.transform.rotation;

        StartPosT2 = T2.transform.position;
        StartRotT2 = T2.transform.rotation;

        StartPosT3 = T3.transform.position;
        StartRotT3 = T3.transform.rotation;

        StartPosGalge = Galge.transform.position;
        StartRotGalge = Galge.transform.rotation;

        StartPosChair = Chair.transform.position;
        StartRotChair = Chair.transform.rotation;

        StartPosDoor = Door.transform.position;
        StartRotDoor = Door.transform.rotation;

        StartPosBox = Box.transform.position;
        StartRotBox = Box.transform.rotation;

        StartPosPed = Ped.transform.position;
        StartRotPed = Ped.transform.rotation;

        StartPosDoll = Doll.transform.position;
        StartRotDoll = Doll.transform.rotation;

        StartPosCan = Can.transform.position;
        StartRotCan = Can.transform.rotation;
    }
}