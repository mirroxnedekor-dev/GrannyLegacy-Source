// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Lava : MonoBehaviour
{
    public Transform lavaBody;
    public TextManager lavaText;
    public AudioSource lavaAudios;
    public PlayerStatus PS;
    public float lavaVerticalHeight;
    public float lavaPoint_1;
    public float lavaPoint_2;
    public float lavaPoint_3;
    public float lavaPoint_4;
    public float lavaPoint_5;
    public float lavaPoint_6;
    public float lavaRiseSpeed = 2.5f;
    public float pointsReached;
    public float riseTimer;
    public float riseTimerMax;
    public float unriseTimerMax;
    public bool risen;
    public bool didTop;
    public bool warned;
    public AudioClip burstLava;
    public AudioClip lavaComeUp;
    public AudioClip lavaMaxSound;
    public ParticleSystem particleLavaBurst;
    public Image lavaScreen;
    public bool pickedCrossBow;
    public bool pickedShotgun;
    public bool pickedPepperSpray;
    public bool pickedFreeze;
    public bool pickedDoubleShotgun;
    public GameObject crossbowHand;
    public GameObject shotgunHand;
    public GameObject pepperHand;
    public GameObject freezeHand;
    public GameObject doubleHand;
    public GameObject radioTF;
    public GameObject bedCam;
    public TMP_Text[] texts;
    public Image[] uiEl;
    public Enter_SC SC;

    public void NewDayReset()
    {
        didTop = false;
        warned = false;
        pointsReached = 0f;
        riseTimer = 0f;
        risen = false;
        lavaVerticalHeight = -16.5f;
    }

    private void Start()
    {
        int num = PlayerPrefs.GetInt("Diff");
        foreach (TMP_Text text in texts)
        {
            text.color = new Color(1f, 0.5134416f, 0f, 1f);
        }
        foreach (Image image in uiEl)
        {
            image.color = new Color(1f, 0.5134416f, 0f, 1f);
        }

        switch (num)
        {
            case 0:
                lavaRiseSpeed = 1.15f;
                break;
            case 1:
                lavaRiseSpeed = 1.4f;
                break;
            case 2:
                lavaRiseSpeed = 1.6f;
                break;
            case 3:
                lavaRiseSpeed = 1.75f;
                break;
            case 4:
                lavaRiseSpeed = 1.95f;
                break;
            case 5:
                lavaRiseSpeed = 2.2f;
                break;
        }
    }

    private void Update()
    {
        if (!risen)
        {
            if (!SC.Entered_SC)
            {
                riseTimer += Time.deltaTime;
            }

            if (riseTimer >= 15f && !warned)
            {
                warned = true;
                lavaText.GetComponent<TMP_Text>().text = "The <u>lava</u> is <b>rising</b> soon...";
                lavaText.Add();
                lavaText.gameObject.SetActive(true);
            }

            if (riseTimer >= riseTimerMax)
            {
                riseTimer = 0f;
                risen = true;
                if (pointsReached == 0f)
                {
                    pointsReached = 1f;
                    lavaText.GetComponent<TMP_Text>().text = "The <u>lava</u> is <b>rising!</b>";
                }
                else if (pointsReached == 1f)
                {
                    pointsReached = 2f;
                    lavaText.GetComponent<TMP_Text>().text = "The <u>lava</u> is <b>rising!</b> +1";
                }
                else if (pointsReached == 2f)
                {
                    pointsReached = 3f;
                    lavaText.GetComponent<TMP_Text>().text = "The <u>lava</u> is <b>rising!</b> +2";
                }
                else if (pointsReached == 3f)
                {
                    pointsReached = 4f;
                    lavaText.GetComponent<TMP_Text>().text = "The <u>lava</u> is <b>rising!</b> +3";
                }
                else if (pointsReached == 4f)
                {
                    pointsReached = 5f;
                    GetComponent<AudioSource>().PlayOneShot(lavaMaxSound);
                    lavaText.GetComponent<TMP_Text>().text = "The <u>lava</u> is <b>rising!</b> +ULTIMATE RISE";
                }

                lavaText.Add();
                lavaText.gameObject.SetActive(true);
                particleLavaBurst.Play();
                GetComponent<AudioSource>().PlayOneShot(burstLava);
                GetComponent<AudioSource>().PlayOneShot(lavaComeUp);
                warned = false;
            }

            if (didTop)
            {
                if (lavaVerticalHeight > lavaPoint_1)
                {
                    lavaVerticalHeight -= Time.deltaTime * lavaRiseSpeed;
                }
                else
                {
                    didTop = false;
                    riseTimer = 0f;
                }
            }

            if (lavaBody.GetComponent<AudioSource>().pitch > 0.8f)
            {
                lavaBody.GetComponent<AudioSource>().pitch -= Time.deltaTime;
            }
        }
        else
        {
            riseTimer += Time.deltaTime;
            if (riseTimer >= unriseTimerMax)
            {
                riseTimer = 0f;
                risen = false;
                warned = false;
                if (pointsReached == 5f)
                {
                    didTop = true;
                    pointsReached = 0f;
                    lavaText.GetComponent<TMP_Text>().text = "The <u>lava</u> is returning to its previous state.";
                    lavaText.Add();
                    lavaText.gameObject.SetActive(true);
                }
            }

            if (pointsReached == 1f)
            {
                if (lavaVerticalHeight < lavaPoint_2)
                {
                    lavaVerticalHeight += Time.deltaTime * lavaRiseSpeed;
                }
            }
            else if (pointsReached == 2f)
            {
                if (lavaVerticalHeight < lavaPoint_3)
                {
                    lavaVerticalHeight += Time.deltaTime * lavaRiseSpeed;
                }
            }
            else if (pointsReached == 3f)
            {
                if (lavaVerticalHeight < lavaPoint_4)
                {
                    lavaVerticalHeight += Time.deltaTime * lavaRiseSpeed;
                }
            }
            else if (pointsReached == 4f)
            {
                if (lavaVerticalHeight < lavaPoint_5)
                {
                    lavaVerticalHeight += Time.deltaTime * lavaRiseSpeed;
                }
            }
            else if (pointsReached == 5f)
            {
                if (lavaVerticalHeight < lavaPoint_6)
                {
                    lavaVerticalHeight += Time.deltaTime * lavaRiseSpeed;
                }
            }

            if (lavaBody.GetComponent<AudioSource>().pitch < 1.3f)
            {
                lavaBody.GetComponent<AudioSource>().pitch += Time.deltaTime;
            }
        }

        lavaBody.transform.localPosition = new Vector3(0f, lavaVerticalHeight, 0f);

        Color color = lavaScreen.color;
        if (PS.Killed)
        {
            if (color.a < 1.01f)
            {
                color.a += Time.deltaTime * 1.5f;
            }
        }
        else if (color.a > 0f)
        {
            color.a -= Time.deltaTime;
        }
        lavaScreen.color = color;

        if (crossbowHand.activeSelf && !pickedCrossBow)
        {
            pickedCrossBow = true;
            Instantiate(radioTF, PS.CameraPivot.transform.position, Quaternion.identity);
        }
        if (shotgunHand.activeSelf && !pickedShotgun)
        {
            pickedShotgun = true;
            Instantiate(radioTF, PS.CameraPivot.transform.position, Quaternion.identity);
        }
        if (pepperHand.activeSelf && !pickedPepperSpray)
        {
            pickedPepperSpray = true;
            Instantiate(radioTF, PS.CameraPivot.transform.position, Quaternion.identity);
        }
        if (freezeHand.activeSelf && !pickedFreeze)
        {
            pickedFreeze = true;
            Instantiate(radioTF, PS.CameraPivot.transform.position, Quaternion.identity);
        }
        if (doubleHand.activeSelf && !pickedDoubleShotgun)
        {
            pickedDoubleShotgun = true;
            Instantiate(radioTF, PS.CameraPivot.transform.position, Quaternion.identity);
        }

        if (bedCam.activeSelf)
        {
            NewDayReset();
        }
    }
}