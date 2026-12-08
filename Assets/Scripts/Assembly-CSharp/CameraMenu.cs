// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class CameraMenu : MonoBehaviour
{
    public GameObject BearTrap1;
    public GameObject BearTrap2;
    public Animation GrannyLook;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject.name == "ColliderTraps")
                {
                    hit.collider.gameObject.SetActive(false);
                    BearTrap1.GetComponent<Animation>().Play("Beartrap");
                    BearTrap1.GetComponent<AudioSource>().Play();
                    BearTrap2.GetComponent<Animation>().Play("Beartrap");
                    BearTrap2.GetComponent<AudioSource>().Play();
                    GrannyLook.CrossFade("Granny_Suspicious", 0.4f);
                }
            }
        }
    }
}