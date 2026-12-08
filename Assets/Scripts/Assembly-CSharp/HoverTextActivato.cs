// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

public class HoverTextActivato : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
    public GameObject T;
    public GameObject SecondP;

    public void OnPointerEnter(PointerEventData eventData)
    {
        T.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        T.SetActive(false);
    }

    private void Update()
    {
        if (!SecondP.activeSelf)
        {
            T.SetActive(false);
        }
    }
}