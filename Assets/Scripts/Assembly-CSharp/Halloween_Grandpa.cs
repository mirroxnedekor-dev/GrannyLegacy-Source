// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class Halloween_Grandpa : MonoBehaviour
{
    public Texture2D SkullTexture;
    public Texture2D ChristmasTexture;
    public Texture2D Default;
    public Texture2D Pride;
    public Texture2D Lava;
    public Texture2D EasterTexture;
    public Texture2D ValentinesTexture;
    public Texture2D MarchTexture;
    public Texture_Changing[] Ts;
    public GameObject Bone;
    public GameObject BoneChest;
    public GameObject Staff;
    public GameObject Wings;
    public Renderer Cane;
    public GameObject[] prideAccessories;

    private void Update()
    {
        if (PlayerPrefs.GetInt("Holiday") == 6)
        {
            if (PlayerPrefs.GetInt("LavaFrance") == 0)
            {
                foreach (Texture_Changing t in Ts)
                {
                    t.Default = Pride;
                }
            }

            BoneChest.SetActive(false);
            Bone.SetActive(false);
            Cane.enabled = true;
            Staff.SetActive(false);
            Wings.SetActive(false);

            foreach (GameObject accessory in prideAccessories)
            {
                accessory.SetActive(true);
            }
        }
        else if (PlayerPrefs.GetInt("Holiday") == 5)
        {
            if (PlayerPrefs.GetInt("LavaFrance") == 0)
            {
                foreach (Texture_Changing t in Ts)
                {
                    t.Default = EasterTexture;
                }
            }

            BoneChest.SetActive(false);
            Bone.SetActive(false);
            Cane.enabled = true;
            Staff.SetActive(false);
            Wings.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 4)
        {
            if (PlayerPrefs.GetInt("LavaFrance") == 0)
            {
                foreach (Texture_Changing t in Ts)
                {
                    t.Default = MarchTexture;
                }
            }

            BoneChest.SetActive(false);
            Bone.SetActive(false);
            Cane.enabled = true;
            Staff.SetActive(false);
            Wings.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 3)
        {
            if (PlayerPrefs.GetInt("LavaFrance") == 0)
            {
                foreach (Texture_Changing t in Ts)
                {
                    t.Default = ValentinesTexture;
                }
            }

            BoneChest.SetActive(false);
            Bone.SetActive(false);
            Cane.enabled = true;
            Staff.SetActive(false);
            Wings.SetActive(false);
        }
        else if (PlayerPrefs.GetInt("Holiday") == 2)
        {
            if (PlayerPrefs.GetInt("LavaFrance") == 0)
            {
                foreach (Texture_Changing t in Ts)
                {
                    t.Default = ChristmasTexture;
                }
            }

            BoneChest.SetActive(false);
            Bone.SetActive(false);
            Staff.SetActive(true);
            Wings.SetActive(true);
            Cane.enabled = false;
        }
        else if (PlayerPrefs.GetInt("Holiday") == 1)
        {
            if (PlayerPrefs.GetInt("LavaFrance") == 0)
            {
                foreach (Texture_Changing t in Ts)
                {
                    t.Default = SkullTexture;
                }
            }

            Bone.SetActive(true);
            BoneChest.SetActive(true);
            Cane.enabled = false;
            Staff.SetActive(false);
            Wings.SetActive(false);
        }
        else
        {
            if (PlayerPrefs.GetInt("LavaFrance") == 0)
            {
                foreach (Texture_Changing t in Ts)
                {
                    t.Default = Default;
                }
            }

            BoneChest.SetActive(false);
            Bone.SetActive(false);
            Cane.enabled = true;
            Staff.SetActive(false);
            Wings.SetActive(false);
        }

        if (PlayerPrefs.GetInt("LavaFrance") == 1)
        {
            foreach (Texture_Changing t in Ts)
            {
                if (Lava != null)
                {
                    t.Default = Lava;
                }
            }
        }
    }
}