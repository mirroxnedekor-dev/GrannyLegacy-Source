// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using UnityEngine;

public class HPA : MonoBehaviour
{
    public HandlePuzzles Puzzles;
    public bool SetHolRoutesUp;

    private void Update()
    {
        if (PlayerPrefs.GetInt("Diff") == 3)
        {
            if (PlayerPrefs.GetInt("Extras") == 1)
            {
                if (Puzzles.PlacedEnginePart
                    && Puzzles.PlacedCarBattery
                    && Puzzles.usedSparkPlug
                    && Puzzles.openedPort
                    && Puzzles.SkruvEngine == 6f
                    && Puzzles.TankFuelled
                    && Puzzles.IsDoorFree
                    && Puzzles.PlacedStick
                    && Puzzles.UsedChainCutter
                    && Puzzles.UsedRustyPadlock
                    && Puzzles.RechargedRobot
                    && PlayerPrefs.GetInt("GlitchesAndShit") == 0)
                {
                    PlayerPrefs.SetInt("EX_AllRouteYes", 1);
                }
            }
            else if (Puzzles.PlacedEnginePart
                && Puzzles.PlacedCarBattery
                && Puzzles.usedSparkPlug
                && Puzzles.openedPort
                && Puzzles.SkruvEngine == 6f
                && Puzzles.TankFuelled
                && Puzzles.IsDoorFree
                && Puzzles.PlacedStick
                && Puzzles.UsedChainCutter
                && Puzzles.UsedRustyPadlock
                && PlayerPrefs.GetInt("GlitchesAndShit") == 0)
            {
                PlayerPrefs.SetInt("EX_AllRouteNo", 1);
            }
        }

        if (PlayerPrefs.GetInt("Diff") == 5 && PlayerPrefs.GetInt("Extras") == 1)
        {
            if (Puzzles.PlacedEnginePart
                && Puzzles.PlacedCarBattery
                && Puzzles.usedSparkPlug
                && Puzzles.openedPort
                && Puzzles.SkruvEngine == 6f
                && Puzzles.TankFuelled
                && Puzzles.IsDoorFree
                && Puzzles.PlacedStick
                && Puzzles.UsedChainCutter
                && Puzzles.UsedRustyPadlock
                && Puzzles.RechargedRobot
                && PlayerPrefs.GetInt("Granny") == 1
                && (PlayerPrefs.GetInt("Grandpa") == 1 || PlayerPrefs.GetInt("Grandpa") == 2))
            {
                SetHolRoutesUp = true;
            }
        }
    }
}