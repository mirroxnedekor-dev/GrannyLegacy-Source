// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System.Collections.Generic;
using UnityEngine;

public class HollowTraps : MonoBehaviour
{
    public Transform[] spawnsTrap;
    public GameObject hollowTrap;
    public float timerSpawnTraps;
    public float maxTimerSpawnTrap = 60f;
    public MobileFPS FPS;
    public List<GameObject> currentTraps = new List<GameObject>();

    public void TrapSpawn()
    {
        foreach (GameObject trap in currentTraps)
        {
            if (trap != null)
            {
                Destroy(trap);
            }
        }

        currentTraps.Clear();

        int num = Random.Range(0, spawnsTrap.Length);
        int num2 = Random.Range(0, spawnsTrap.Length);
        while (num2 == num)
        {
            num2 = Random.Range(0, spawnsTrap.Length);
        }

        currentTraps.Add(Instantiate(hollowTrap, spawnsTrap[num].position, spawnsTrap[num].rotation));
        currentTraps.Add(Instantiate(hollowTrap, spawnsTrap[num2].position, spawnsTrap[num2].rotation));
    }

    private void Update()
    {
        if (FPS.AbleToMove)
        {
            timerSpawnTraps += Time.deltaTime;
            if (timerSpawnTraps >= maxTimerSpawnTrap)
            {
                timerSpawnTraps = 0f;
                TrapSpawn();
            }
        }
    }
}