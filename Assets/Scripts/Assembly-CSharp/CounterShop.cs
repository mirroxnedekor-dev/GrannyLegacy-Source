// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using TMPro;

public class CounterShop : MonoBehaviour
{
    public TMP_Text ListNumb;
    public float CurrentList = 1f;
    public GameObject NextB;
    public GameObject BackB;
    public GameObject L1;
    public GameObject L2;
    public GameObject L3;
    public GameObject L4;
    public GameObject Inventory;
    public GameObject[] DisableOnInventory;

    private int _lastList = -1;
    private int _lastInventoryState = -1;

    private void OnEnable()
    {
        _lastList = -1;
        _lastInventoryState = -1;
        RefreshPage();
        RefreshInventoryObjects();
    }

    public void Back()
    {
        CurrentList = Mathf.Clamp(CurrentList - 1f, 1f, 4f);
        RefreshPage();
    }

    public void Next()
    {
        CurrentList = Mathf.Clamp(CurrentList + 1f, 1f, 4f);
        RefreshPage();
    }

    private void Update()
    {
        RefreshPage();
        RefreshInventoryObjects();
    }

    private void RefreshPage()
    {
        int listIndex = (int)CurrentList;
        if (listIndex == _lastList)
        {
            return;
        }

        _lastList = listIndex;

        switch (listIndex)
        {
            case 1:
                SetPageState("1 / 4", false, true, true, false, false, false);
                break;
            case 2:
                SetPageState("2 / 4", true, true, false, true, false, false);
                break;
            case 3:
                SetPageState("3 / 4", true, true, false, false, true, false);
                break;
            case 4:
                SetPageState("4 / 4", true, false, false, false, false, true);
                break;
        }
    }

    private void SetPageState(string label, bool backActive, bool nextActive, bool l1, bool l2, bool l3, bool l4)
    {
        if (ListNumb != null)
        {
            ListNumb.text = label;
        }

        SetActiveSafe(BackB, backActive);
        SetActiveSafe(NextB, nextActive);
        SetActiveSafe(L1, l1);
        SetActiveSafe(L2, l2);
        SetActiveSafe(L3, l3);
        SetActiveSafe(L4, l4);
    }

    private void RefreshInventoryObjects()
    {
        if (Inventory == null || DisableOnInventory == null)
        {
            return;
        }

        int targetState = Inventory.activeSelf ? 0 : 1;
        if (targetState == _lastInventoryState)
        {
            return;
        }

        _lastInventoryState = targetState;
        bool enable = targetState == 1;

        for (int i = 0; i < DisableOnInventory.Length; i++)
        {
            SetActiveSafe(DisableOnInventory[i], enable);
        }
    }

    private static void SetActiveSafe(GameObject go, bool active)
    {
        if (go != null && go.activeSelf != active)
        {
            go.SetActive(active);
        }
    }
}