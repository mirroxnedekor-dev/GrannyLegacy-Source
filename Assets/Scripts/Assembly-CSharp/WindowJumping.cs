// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections;
using UnityEngine;

public class WindowJumping : MonoBehaviour
{
    public bool WentOutside;
    public bool IsJumping;
    public float Timer1;
    public float Timer2;
    public GameObject Player;
    public Animation CamGoOutside;
    public Animation CamGoInside;
    public GameObject Camera;
    public GameObject CamPivot;
    public Transform PosOutside;
    public Transform PosInside;
    public Animation Window;
    public BGManager BGManager;

    private IEnumerator GoingInside()
    {
        Timer2 = CamGoInside.GetComponent<Animation>().GetClip("CamOutToIn").length;
        yield return new WaitForSeconds(Timer2);
        Camera.transform.parent = CamPivot.transform;
        Player.SetActive(true);
        Camera.GetComponent<Animation>().Play("idle");
        Camera.transform.localPosition = Vector3.zero;
        Camera.transform.localRotation = Quaternion.identity;
        WentOutside = false;
        IsJumping = false;
        Camera.transform.localScale = new Vector3(1f, 1f, 1f);
        CamGoInside.gameObject.SetActive(false);
    }

    private IEnumerator GoingOutside()
    {
        yield return new WaitForSeconds(Timer1);
        Camera.transform.parent = CamPivot.transform;
        Camera.GetComponent<Animation>().Play("idle");
        Player.SetActive(true);
        Camera.transform.localPosition = Vector3.zero;
        Camera.transform.localRotation = Quaternion.identity;
        WentOutside = true;
        IsJumping = false;
        Camera.transform.localScale = new Vector3(1f, 1f, 1f);
        CamGoOutside.gameObject.SetActive(false);
    }

    public void JumpInside()
    {
        IsJumping = true;
        Player.transform.rotation = PosInside.rotation;
        Player.SetActive(false);
        Player.transform.position = new Vector3(PosInside.position.x, 14.2918f, PosInside.position.z);
        Window.Play("WindowOpenClose");
        Player.GetComponent<MobileFPS>().ResetRotation();
        Camera.GetComponent<Animation>().Play("idle");
        Camera.transform.parent = CamGoInside.transform;
        Camera.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
        Camera.transform.localPosition = new Vector3(0f, 0f, 0f);
        CamGoInside.gameObject.SetActive(true);
        BGManager.InHouse = true;
        BGManager.InOutside = false;
        StartCoroutine(GoingInside());
    }

    public void JumpOutside()
    {
        IsJumping = true;
        Player.SetActive(false);
        Player.transform.rotation = PosOutside.rotation;
        Player.transform.position = PosOutside.position;
        Window.Play("WindowOpenClose");
        Player.GetComponent<MobileFPS>().ResetRotation();
        Camera.GetComponent<Animation>().Play("idle");
        Camera.transform.parent = CamGoOutside.transform;
        Camera.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
        Camera.transform.localPosition = new Vector3(0f, 0f, 0f);
        CamGoOutside.gameObject.SetActive(true);
        BGManager.InHouse = false;
        BGManager.InOutside = true;
        StartCoroutine(GoingOutside());
    }
}