// ============================================================================
// Restored from IL2CPP & fixed by mirroxnedekor (TikTok: @mirroxnedekor)
// Telegram: https://t.me/Kahium
// Ready to compile & build in Unity 2022.3 LTS
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SeedManager : MonoBehaviour
{
    private class OriginalState
    {
        public Vector3 pos;
        public Quaternion rot;
        public bool active;
        public bool kinematic;
    }

    public List<GameObject> allItems = new List<GameObject>();
    public List<PuzzleDef> puzzleDefs = new List<PuzzleDef>();
    public List<string> requiredEscapeItemNames = new List<string>();
    public SpawnArea[] spawnAreas;
    public int Seed = 12345;
    public bool RandomizeSeed = true;
    public bool activatePlacedItems = true;
    public bool fillAllFreeSpawns = true;
    public bool Rigid;
    public float EscapeItemPuzzleChance = 0.7f;
    public System.Random rnd;
    public Dictionary<string, GameObject> itemsByName;
    public HashSet<string> usedItemNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    public HashSet<Transform> usedPuzzleSpawns = new HashSet<Transform>();
    public Dictionary<string, bool> puzzleHasItem = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

    private const int MaxAttempts = 50;
    private Dictionary<GameObject, OriginalState> originalStates = new Dictionary<GameObject, OriginalState>();
    private bool statesSaved = false;

    private void Awake()
    {
        BuildLookup();
    }

    private void Start()
    {
        GeneratePlacement();
    }

    public void BuildLookup()
    {
        itemsByName = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);
        if (allItems == null) return;

        foreach (GameObject itemObj in allItems)
        {
            if (itemObj == null) continue;

            if (!itemObj.scene.IsValid())
            {
                Debug.LogWarning($"[SeedManager] Объект '{itemObj.name}' в allItems — это ПРЕФАБ, а не объект со сцены! Он не будет двигаться в сцене.");
            }

            ItemSeedData seedData = itemObj.GetComponent<ItemSeedData>();
            if (seedData == null) continue;

            string itemName = seedData.itemName != null ? seedData.itemName.Trim() : "";
            if (!string.IsNullOrEmpty(itemName) && !itemsByName.ContainsKey(itemName))
            {
                itemsByName[itemName] = itemObj;
            }
        }
    }

    public bool DetectCircularDependencies()
    {
        Dictionary<string, List<string>> graph = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        if (puzzleDefs == null) return false;

        foreach (PuzzleDef pDef in puzzleDefs)
        {
            if (pDef == null || string.IsNullOrEmpty(pDef.puzzleName)) continue;

            string puzzleNode = "puzzle:" + pDef.puzzleName;
            if (!graph.ContainsKey(puzzleNode))
                graph[puzzleNode] = new List<string>();

            if (pDef.requiredItemNames != null)
            {
                foreach (string reqItem in pDef.requiredItemNames)
                {
                    if (string.IsNullOrEmpty(reqItem)) continue;
                    string itemNode = "item:" + reqItem.Trim();
                    if (!graph.ContainsKey(itemNode))
                        graph[itemNode] = new List<string>();

                    graph[puzzleNode].Add(itemNode);
                }
            }
        }

        if (itemsByName == null) return false;

        foreach (KeyValuePair<string, GameObject> kvp in itemsByName)
        {
            string itemName = kvp.Key;
            if (string.IsNullOrEmpty(itemName)) continue;

            string itemNode = "item:" + itemName;
            if (!graph.ContainsKey(itemNode))
                graph[itemNode] = new List<string>();

            PuzzleDef containerPuzzle = GetEffectivePuzzleOfItem(itemName, null);
            if (containerPuzzle != null && !string.IsNullOrEmpty(containerPuzzle.puzzleName))
            {
                string containerNode = "puzzle:" + containerPuzzle.puzzleName;
                if (!graph.ContainsKey(containerNode))
                    graph[containerNode] = new List<string>();

                graph[itemNode].Add(containerNode);
            }
        }

        Dictionary<string, int> color = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (string key in graph.Keys)
            color[key] = 0;

        bool hasCycle = false;

        void Dfs(string node)
        {
            if (hasCycle) return;
            color[node] = 1;

            List<string> neighbors;
            if (graph.TryGetValue(node, out neighbors) && neighbors != null)
            {
                for (int i = 0; i < neighbors.Count; i++)
                {
                    string neighbor = neighbors[i];
                    if (!color.ContainsKey(neighbor))
                        color[neighbor] = 0;

                    int neighborColor = color[neighbor];
                    if (neighborColor == 1)
                    {
                        hasCycle = true;
                        return;
                    }
                    if (neighborColor == 0)
                    {
                        Dfs(neighbor);
                        if (hasCycle) return;
                    }
                }
            }

            color[node] = 2;
        }

        foreach (string node in graph.Keys)
        {
            if (color[node] == 0)
                Dfs(node);

            if (hasCycle) break;
        }

        return hasCycle;
    }

    public void GeneratePlacement()
    {
        if (!statesSaved)
        {
            SaveOriginalStates();
            statesSaved = true;
        }

        if (PlayerPrefs.GetInt("RandomSeed") == 1 && RandomizeSeed)
        {
            Seed = UnityEngine.Random.Range(0, 999999999);
        }
        else if (PlayerPrefs.HasKey("GameSeed"))
        {
            Seed = PlayerPrefs.GetInt("GameSeed");
        }

        BuildLookup();

        int withSeedData = allItems != null ? allItems.Count(i => i != null && i.GetComponent<ItemSeedData>() != null) : 0;
        int validPuzzles = puzzleDefs != null ? puzzleDefs.Count(p => p != null && p.spawnPoint != null) : 0;
        int validAreas = spawnAreas != null ? spawnAreas.Count(a => a != null && a.freeSpots != null && a.freeSpots.Length > 0 && a.maxItems > 0) : 0;
        int totalFreeSpots = spawnAreas != null ? spawnAreas.Where(a => a != null && a.freeSpots != null).Sum(a => Mathf.Min(a.maxItems, a.freeSpots.Count(s => s != null))) : 0;

        Debug.Log($"[SeedManager] Старт (Seed={Seed}). allItems={allItems?.Count ?? 0} (с ItemSeedData={withSeedData}), Puzzles(valid)={validPuzzles}/{puzzleDefs?.Count ?? 0}, Areas(valid)={validAreas}/{spawnAreas?.Length ?? 0}, Всего свободных слотов={totalFreeSpots}");

        int attempts = 0;
        bool success = false;
        int placedInFreeAreas = 0;

        while (attempts < MaxAttempts && !success)
        {
            attempts++;
            placedInFreeAreas = 0;
            rnd = new System.Random(Seed + attempts);
            RestoreOriginalStates();

            if (usedItemNames == null) usedItemNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            else usedItemNames.Clear();

            if (usedPuzzleSpawns == null) usedPuzzleSpawns = new HashSet<Transform>();
            else usedPuzzleSpawns.Clear();

            if (puzzleHasItem == null) puzzleHasItem = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            else puzzleHasItem.Clear();

            if (puzzleDefs != null)
            {
                foreach (PuzzleDef pDef in puzzleDefs)
                {
                    if (pDef != null && !string.IsNullOrEmpty(pDef.puzzleName))
                        puzzleHasItem[pDef.puzzleName] = false;
                }
            }

            if (spawnAreas != null)
            {
                foreach (SpawnArea area in spawnAreas)
                {
                    if (area != null)
                    {
                        area.currentItems = 0;
                        if (area.usedSpots == null) area.usedSpots = new List<Transform>();
                        else area.usedSpots.Clear();
                    }
                }
            }

            List<GameObject> candidateItems = (allItems != null)
                ? allItems.Where(i => i != null && i.GetComponent<ItemSeedData>() != null).ToList()
                : new List<GameObject>();

            List<PuzzleDef> sortedPuzzles = (puzzleDefs != null)
                ? puzzleDefs.Where(p => p != null && p.spawnPoint != null).OrderBy(p => p.Priority).ToList()
                : new List<PuzzleDef>();

            Dictionary<PuzzleDef, List<GameObject>> puzzleAllowedItems = new Dictionary<PuzzleDef, List<GameObject>>();
            foreach (PuzzleDef puzzle in sortedPuzzles)
            {
                List<GameObject> allowed = candidateItems
                    .Where(i =>
                    {
                        ItemSeedData d = i.GetComponent<ItemSeedData>();
                        return d != null && !string.IsNullOrEmpty(d.itemName) && !usedItemNames.Contains(d.itemName.Trim()) && d.category != 4;
                    })
                    .Where(i => IsItemAllowedForPuzzle(i, puzzle))
                    .Where(i => IsSafeContainerPlacement(i, puzzle))
                    .ToList();
                puzzleAllowedItems[puzzle] = allowed;
            }

            Dictionary<PuzzleDef, GameObject> reservedForPuzzle = new Dictionary<PuzzleDef, GameObject>();
            foreach (PuzzleDef puzzle in sortedPuzzles)
            {
                reservedForPuzzle[puzzle] = null;
                List<GameObject> allowedList;
                if (puzzleAllowedItems.TryGetValue(puzzle, out allowedList) && allowedList != null && allowedList.Count > 0)
                {
                    GameObject chosenItem = allowedList[rnd.Next(allowedList.Count)];
                    reservedForPuzzle[puzzle] = chosenItem;

                    foreach (PuzzleDef otherPuzzle in puzzleAllowedItems.Keys)
                    {
                        if (otherPuzzle != puzzle && puzzleAllowedItems[otherPuzzle] != null)
                            puzzleAllowedItems[otherPuzzle].Remove(chosenItem);
                    }
                }
            }

            if (requiredEscapeItemNames != null && itemsByName != null)
            {
                foreach (string rawEscapeName in requiredEscapeItemNames)
                {
                    if (string.IsNullOrEmpty(rawEscapeName)) continue;
                    string escapeItemName = rawEscapeName.Trim();

                    GameObject item;
                    if (itemsByName.TryGetValue(escapeItemName, out item) && item != null)
                    {
                        if (!reservedForPuzzle.Values.Any(v => v == item))
                        {
                            if (EscapeItemPuzzleChance > rnd.NextDouble() && sortedPuzzles.Count > 0)
                            {
                                List<PuzzleDef> eligiblePuzzles = sortedPuzzles
                                    .Where(p => !usedPuzzleSpawns.Contains(p.spawnPoint) && reservedForPuzzle[p] == null && IsItemAllowedForPuzzle(item, p))
                                    .ToList();

                                if (eligiblePuzzles.Count > 0)
                                {
                                    PuzzleDef chosenPuz = eligiblePuzzles[rnd.Next(eligiblePuzzles.Count)];
                                    PlaceItemAtTransform(item, chosenPuz.spawnPoint, false);
                                    usedPuzzleSpawns.Add(chosenPuz.spawnPoint);
                                    usedItemNames.Add(escapeItemName);
                                    if (!string.IsNullOrEmpty(chosenPuz.puzzleName))
                                        puzzleHasItem[chosenPuz.puzzleName] = true;
                                    continue;
                                }
                            }

                            if (TryPlaceItemInFreeArea(item))
                            {
                                usedItemNames.Add(escapeItemName);
                                placedInFreeAreas++;
                            }
                        }
                    }
                }
            }

            foreach (PuzzleDef pDef in sortedPuzzles)
            {
                if (!usedPuzzleSpawns.Contains(pDef.spawnPoint))
                {
                    GameObject assignedItem;
                    if (reservedForPuzzle.TryGetValue(pDef, out assignedItem) && assignedItem != null)
                    {
                        ItemSeedData sData = assignedItem.GetComponent<ItemSeedData>();
                        string itemName = (sData != null && sData.itemName != null) ? sData.itemName.Trim() : "";

                        if (!string.IsNullOrEmpty(itemName) && usedItemNames.Contains(itemName))
                        {
                            reservedForPuzzle[pDef] = null;
                        }
                        else
                        {
                            PlaceItemAtTransform(assignedItem, pDef.spawnPoint, false);
                            usedPuzzleSpawns.Add(pDef.spawnPoint);
                            if (!string.IsNullOrEmpty(itemName))
                                usedItemNames.Add(itemName);
                            if (!string.IsNullOrEmpty(pDef.puzzleName))
                                puzzleHasItem[pDef.puzzleName] = true;
                        }
                    }
                }
            }

            foreach (PuzzleDef puzzle in sortedPuzzles)
            {
                if (!usedPuzzleSpawns.Contains(puzzle.spawnPoint) && (!puzzleHasItem.ContainsKey(puzzle.puzzleName) || !puzzleHasItem[puzzle.puzzleName]))
                {
                    List<GameObject> pool1 = candidateItems
                        .Where(i =>
                        {
                            ItemSeedData d = i.GetComponent<ItemSeedData>();
                            return d != null && !string.IsNullOrEmpty(d.itemName) && !usedItemNames.Contains(d.itemName.Trim()) && d.category != 4;
                        })
                        .Where(i => IsItemAllowedForPuzzle(i, puzzle))
                        .ToList();

                    List<GameObject> pool = pool1;
                    if (pool.Count == 0)
                    {
                        pool = candidateItems
                            .Where(i =>
                            {
                                ItemSeedData d = i.GetComponent<ItemSeedData>();
                                return d != null && !string.IsNullOrEmpty(d.itemName) && !usedItemNames.Contains(d.itemName.Trim()) && d.category != 4;
                            })
                            .ToList();
                    }

                    if (pool.Count > 0)
                    {
                        GameObject chosen = pool[rnd.Next(pool.Count)];
                        ItemSeedData sData = chosen.GetComponent<ItemSeedData>();
                        string itemName = (sData != null && sData.itemName != null) ? sData.itemName.Trim() : "";
                        PlaceItemAtTransform(chosen, puzzle.spawnPoint, false);
                        usedPuzzleSpawns.Add(puzzle.spawnPoint);
                        if (!string.IsNullOrEmpty(itemName))
                            usedItemNames.Add(itemName);
                        if (!string.IsNullOrEmpty(puzzle.puzzleName))
                            puzzleHasItem[puzzle.puzzleName] = true;
                    }
                }
            }

            if (fillAllFreeSpawns && allItems != null)
            {
                List<GameObject> remainingItems = allItems
                    .Where(i =>
                    {
                        if (i == null) return false;
                        ItemSeedData d = i.GetComponent<ItemSeedData>();
                        return d != null && !string.IsNullOrEmpty(d.itemName) && !usedItemNames.Contains(d.itemName.Trim());
                    })
                    .ToList();

                Shuffle(remainingItems);

                foreach (GameObject remItem in remainingItems)
                {
                    if (TryPlaceItemInFreeArea(remItem))
                    {
                        string itemName = remItem.GetComponent<ItemSeedData>().itemName.Trim();
                        usedItemNames.Add(itemName);
                        placedInFreeAreas++;
                    }
                }
            }

            if (!DetectCircularDependencies() && ValidatePuzzleDependencies())
            {
                success = true;
            }
        }

        if (!success)
        {
            Debug.LogWarning($"[SeedManager] Не удалось подобрать валидную расстановку за {MaxAttempts} попыток! Откат к исходным позициям.");
            RestoreOriginalStates();
        }

        Debug.Log($"[SeedManager] Завершено за {attempts} попыток. success={success}, реально размещено={usedItemNames.Count} (в пазлах={usedPuzzleSpawns.Count}, в свободных зонах={placedInFreeAreas})");
    }

    public PuzzleDef GetEffectivePuzzleOfItem(string itemName, HashSet<string> visited)
    {
        if (string.IsNullOrEmpty(itemName)) return null;
        itemName = itemName.Trim();

        if (visited == null) visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (visited.Contains(itemName)) return null;
        visited.Add(itemName);

        GameObject itemObj;
        if (itemsByName == null || !itemsByName.TryGetValue(itemName, out itemObj) || itemObj == null)
            return null;

        if (puzzleDefs != null)
        {
            foreach (PuzzleDef pDef in puzzleDefs)
            {
                if (pDef == null || pDef.spawnPoint == null) continue;
                if (Vector3.Distance(itemObj.transform.position, pDef.spawnPoint.position) < 0.01f)
                    return pDef;
            }
        }

        if (allItems != null)
        {
            foreach (GameObject containerObj in allItems)
            {
                if (containerObj == null) continue;
                ItemSeedData seedComp = containerObj.GetComponent<ItemSeedData>();
                if (seedComp != null && seedComp.containedItems != null && seedComp.containedItems.Count > 0)
                {
                    bool containsTarget = seedComp.containedItems.Any(x => !string.IsNullOrEmpty(x) && string.Equals(x.Trim(), itemName, StringComparison.OrdinalIgnoreCase));
                    if (containsTarget)
                    {
                        PuzzleDef containerPuzzle = GetEffectivePuzzleOfItem(seedComp.itemName, visited);
                        if (containerPuzzle != null) return containerPuzzle;

                        if (puzzleDefs != null)
                        {
                            foreach (PuzzleDef pDef in puzzleDefs)
                            {
                                if (pDef == null || pDef.spawnPoint == null) continue;
                                if (Vector3.Distance(containerObj.transform.position, pDef.spawnPoint.position) < 0.01f)
                                    return pDef;
                            }
                        }
                    }
                }
            }
        }

        return null;
    }

    public bool IsItemAllowedForPuzzle(GameObject item, PuzzleDef puzzle)
    {
        if (item == null || puzzle == null) return false;
        ItemSeedData d = item.GetComponent<ItemSeedData>();
        if (d == null || string.IsNullOrEmpty(d.itemName)) return false;

        string itemName = d.itemName.Trim();

        if (puzzle.allowedItemNames != null && puzzle.allowedItemNames.Count > 0)
        {
            return puzzle.allowedItemNames.Any(x => !string.IsNullOrEmpty(x) && string.Equals(x.Trim(), itemName, StringComparison.OrdinalIgnoreCase));
        }

        if (puzzle.excludeItemNames != null && puzzle.excludeItemNames.Count > 0)
        {
            return !puzzle.excludeItemNames.Any(x => !string.IsNullOrEmpty(x) && string.Equals(x.Trim(), itemName, StringComparison.OrdinalIgnoreCase));
        }

        return true;
    }

    private bool IsSafeContainerPlacement(GameObject containerItem, PuzzleDef candidatePuzzle)
    {
        if (containerItem == null || candidatePuzzle == null) return true;
        ItemSeedData d = containerItem.GetComponent<ItemSeedData>();
        if (d == null) return true;

        if (d.containedItems != null && d.containedItems.Count > 0 && puzzleDefs != null)
        {
            foreach (string containedItem in d.containedItems)
            {
                if (string.IsNullOrEmpty(containedItem)) continue;
                string cTrim = containedItem.Trim();

                foreach (PuzzleDef pDef in puzzleDefs)
                {
                    if (pDef != null && pDef.requiredItemNames != null && pDef.spawnPoint == candidatePuzzle.spawnPoint)
                    {
                        if (pDef.requiredItemNames.Any(r => !string.IsNullOrEmpty(r) && string.Equals(r.Trim(), cTrim, StringComparison.OrdinalIgnoreCase)))
                            return false;
                    }
                }
            }
        }

        return true;
    }

    public void PlaceItemAtTransform(GameObject item, Transform t, bool isFreeSpawn)
    {
        if (item == null || t == null) return;

        if (activatePlacedItems)
            item.SetActive(true);

        item.transform.position = t.position;
        item.transform.rotation = t.rotation;

        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = !isFreeSpawn || !Rigid;
        }
    }

    public void PlaceItemInFreeArea(GameObject item)
    {
        TryPlaceItemInFreeArea(item);
    }

    private bool TryPlaceItemInFreeArea(GameObject item)
    {
        if (item == null || spawnAreas == null) return false;
        ItemSeedData d = item.GetComponent<ItemSeedData>();
        if (d == null || string.IsNullOrEmpty(d.itemName)) return false;

        string itemName = d.itemName.Trim();

        List<SpawnArea> validAreas = spawnAreas
            .Where(a => a != null && a.freeSpots != null && a.currentItems < a.maxItems && a.freeSpots.Length != 0 &&
                   (a.allowedItemNames == null || a.allowedItemNames.Count == 0 ||
                    a.allowedItemNames.Any(n => !string.IsNullOrEmpty(n) && string.Equals(n.Trim(), itemName, StringComparison.OrdinalIgnoreCase))))
            .ToList();

        Shuffle(validAreas);

        foreach (SpawnArea area in validAreas)
        {
            if (area == null || area.freeSpots == null) continue;

            List<Transform> freeSpots = area.freeSpots
                .Where(s => s != null && (area.usedSpots == null || !area.usedSpots.Contains(s)))
                .ToList();

            if (freeSpots.Count > 0)
            {
                Transform chosenTransform = freeSpots[rnd.Next(freeSpots.Count)];
                PlaceItemAtTransform(item, chosenTransform, true);
                area.currentItems++;
                if (area.usedSpots == null) area.usedSpots = new List<Transform>();
                area.usedSpots.Add(chosenTransform);
                return true;
            }
        }

        return false;
    }

    public void PlaceItemInSpecificFreeArea(GameObject item, SpawnArea area)
    {
        if (item == null || area == null || area.freeSpots == null) return;

        List<Transform> freeSpots = area.freeSpots
            .Where(s => s != null && (area.usedSpots == null || !area.usedSpots.Contains(s)))
            .ToList();

        if (freeSpots.Count == 0) return;

        Transform chosen = freeSpots[rnd.Next(freeSpots.Count)];
        PlaceItemAtTransform(item, chosen, true);
        area.currentItems++;
        if (area.usedSpots == null) area.usedSpots = new List<Transform>();
        area.usedSpots.Add(chosen);
    }

    public void RestoreOriginalStates()
    {
        if (originalStates == null) return;

        foreach (KeyValuePair<GameObject, OriginalState> kvp in originalStates)
        {
            GameObject itemObj = kvp.Key;
            OriginalState state = kvp.Value;

            if (itemObj != null && state != null)
            {
                itemObj.SetActive(state.active);
                itemObj.transform.position = state.pos;
                itemObj.transform.rotation = state.rot;

                Rigidbody rb = itemObj.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.isKinematic = state.kinematic;
            }
        }
    }

    private void SaveOriginalStates()
    {
        if (originalStates == null) originalStates = new Dictionary<GameObject, OriginalState>();
        else originalStates.Clear();

        if (allItems == null) return;

        foreach (GameObject itemObj in allItems)
        {
            if (itemObj == null) continue;
            Rigidbody rb = itemObj.GetComponent<Rigidbody>();
            OriginalState state = new OriginalState
            {
                pos = itemObj.transform.position,
                rot = itemObj.transform.rotation,
                active = itemObj.activeSelf,
                kinematic = rb != null ? rb.isKinematic : true
            };
            originalStates[itemObj] = state;
        }
    }

    public void Shuffle<T>(List<T> list)
    {
        if (list == null || rnd == null) return;

        int i = list.Count - 1;
        while (i > 0)
        {
            int j = rnd.Next(i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
            i--;
        }
    }

    public bool ValidatePuzzleDependencies()
    {
        if (itemsByName == null) return false;

        Dictionary<string, PuzzleDef> itemToPuzzle = new Dictionary<string, PuzzleDef>(StringComparer.OrdinalIgnoreCase);
        foreach (KeyValuePair<string, GameObject> kvp in itemsByName)
        {
            if (!string.IsNullOrEmpty(kvp.Key))
                itemToPuzzle[kvp.Key] = GetEffectivePuzzleOfItem(kvp.Key, null);
        }

        Dictionary<string, HashSet<string>> puzzleContents = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        if (puzzleDefs != null)
        {
            foreach (PuzzleDef pDef in puzzleDefs)
            {
                if (pDef != null && !string.IsNullOrEmpty(pDef.puzzleName) && !puzzleContents.ContainsKey(pDef.puzzleName))
                    puzzleContents[pDef.puzzleName] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        HashSet<string> baseAvailable = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string itemName in itemsByName.Keys)
        {
            PuzzleDef pDef;
            if (itemToPuzzle.TryGetValue(itemName, out pDef) && pDef != null && !string.IsNullOrEmpty(pDef.puzzleName))
            {
                HashSet<string> set;
                if (!puzzleContents.TryGetValue(pDef.puzzleName, out set))
                {
                    set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    puzzleContents[pDef.puzzleName] = set;
                }
                set.Add(itemName);
            }
            else
            {
                baseAvailable.Add(itemName);
            }
        }

        HashSet<string> allRelevant = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (puzzleDefs != null)
        {
            foreach (PuzzleDef pDef in puzzleDefs)
            {
                if (pDef != null && pDef.requiredItemNames != null)
                {
                    foreach (string req in pDef.requiredItemNames)
                    {
                        if (!string.IsNullOrEmpty(req))
                            allRelevant.Add(req.Trim());
                    }
                }
            }
        }

        if (requiredEscapeItemNames != null)
        {
            foreach (string esc in requiredEscapeItemNames)
            {
                if (!string.IsNullOrEmpty(esc))
                    allRelevant.Add(esc.Trim());
            }
        }

        HashSet<string> reachable = new HashSet<string>(baseAvailable, StringComparer.OrdinalIgnoreCase);
        HashSet<string> openedPuzzles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        bool changed = true;
        while (changed)
        {
            changed = false;
            if (puzzleDefs != null)
            {
                foreach (PuzzleDef pDef in puzzleDefs)
                {
                    if (pDef != null && !string.IsNullOrEmpty(pDef.puzzleName) && !openedPuzzles.Contains(pDef.puzzleName))
                    {
                        bool canOpen = true;
                        if (pDef.requiredItemNames != null && pDef.requiredItemNames.Count > 0)
                        {
                            for (int i = 0; i < pDef.requiredItemNames.Count; i++)
                            {
                                string req = pDef.requiredItemNames[i];
                                if (!string.IsNullOrEmpty(req) && !reachable.Contains(req.Trim()))
                                {
                                    canOpen = false;
                                    break;
                                }
                            }
                        }

                        if (canOpen)
                        {
                            openedPuzzles.Add(pDef.puzzleName);
                            HashSet<string> contents;
                            if (puzzleContents.TryGetValue(pDef.puzzleName, out contents))
                            {
                                foreach (string item in contents)
                                    reachable.Add(item);
                            }
                            changed = true;
                        }
                    }
                }
            }
        }

        foreach (string req in allRelevant)
        {
            if (!reachable.Contains(req) && GetEffectivePuzzleOfItem(req, null) != null)
                return false;
        }

        return true;
    }

}