using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class LevelSpawner : MonoBehaviour
{
    public int width = 28;
    public int height = 29;

    public GadgetType[] gadgetsToSpawn = new GadgetType[0];
    public bool shouldSpawnPowerPellet = false;
    [Header("Ghost Poisson Lambda")]
    public float lambdaBlinky = 1.5f;
    public float lambdaInky = 1.0f;
    public float lambdaPinky = 1.0f;
    public float lambdaClyde = 0.7f;
    public float lambdaSleepy = 0.5f;
    public float lambdaGlitchy = 0.3f;

    public Transform unmovableParent;
    public Transform movableParent;
    public LayerMask obstacleLayer;
    
    public List<Tile> allTiles;
    public Tile road;
    public Tile empty;
    public Tile leftLine;
    public Tile rightLine;

    public Passage passageL;
    public Passage passageR;

    public Router router;
    public Pellet pellet;
    public PowerPellet powerPellet;
    public GhostBase ghost;
    public GhostBlinky ghostB;
    public GhostSleepy ghostS;
    public GhostInky ghostI;
    public GhostPinky ghostP;
    public GhostClyde ghostC;
    public GhostFunky ghostF;
    public GhostSue ghostSu;
    public GhostGlitchy ghostG;

    public Gadget gadgetBeam;
    public Gadget gadgetBomb;
    public Gadget gadgetChild;
    public Gadget gadgetElectric;
    public Gadget gadgetFire;
    public Gadget gadgetFreeze;
    public Gadget gadgetGiant;
    public Gadget gadgetLaser;
    public Gadget gadgetMagnet;
    public Gadget gadgetRadar;
    public Gadget gadgetStealth;
    public Gadget gadgetTornado;

    public CircleGlitch circlePlane;
    public ParticlePlane particlePlane;
    
    private Cell[,] _grid;
    
    // 重点：地图数据
    public int seed = 45678;
    private string mazeData;
    private char[][] lines = new char[29][];

    private List<Vector2>[] corners = new List<Vector2>[4];

    private void Awake()
    {
        for (int i = 0; i < 4; i++)
        {
            corners[i] = new List<Vector2>();
        }
    }

    public IEnumerator Generate()
    {
        Random.InitState(seed);
        ClearGrid();
        yield return null;
        GenerateGrid();
        yield return null;
        GenerateAscii();
        yield return null;
        yield return StartCoroutine(GenParticlePlane());
        yield return StartCoroutine(GenTile());
        yield return StartCoroutine(GenPellet());
        yield return StartCoroutine(GenRouter());
        yield return StartCoroutine(GenCrossGhost());
        yield return StartCoroutine(GenCornerGhost());
    }

    // private void GenByStep()
    // {
    //     GenParticlePlane();
    //     GenTile();
    //     GenPellet();
    //     GenRouter();
    //     GenCrossGhost();
    //     GenCornerGhost();
    // }

    private void ClearGrid()
    {   
        // Debug.Log("Level Cleared!");
        foreach (Transform child in unmovableParent)
        {   
            if (!child.gameObject.activeSelf) continue;
            PoolObject poolObj = child.GetComponent<PoolObject>();
            if (poolObj != null)
            {
                PoolManager.Instance.Return(poolObj);
            }
        }

        for (int i = 0; i < 4; i++)
        {
            corners[i].Clear();
        }
    }

    void GenerateGrid()
    {
        _grid = new Cell[width, height];
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = new Cell(allTiles, new Vector2Int(x, y), unmovableParent);
                _grid[x, y] = cell;
            }
        }
    }

    void GenerateAscii()
    {
        var asciiGenerator = new AsciiMazeGenerator(seed);
        string rawMaze = asciiGenerator.GenerateMaze();
        mazeData = asciiGenerator.FormatMaze(rawMaze);
        // System.IO.File.WriteAllText("./result.txt", mazeData);
        // Debug.Log("maze has saved to result.txt ! ");
    }

    private void SpawnPassage(int z)
    {
        Vector3 leftPos = new Vector3(-1, 0f, z);
        Vector3 rightPos = new Vector3(28, 0f, z);

        PoolManager.Instance.Get<Passage>(passageL.key, leftPos, Quaternion.identity, unmovableParent);
        PoolManager.Instance.Get<Passage>(passageR.key, rightPos, Quaternion.identity, unmovableParent);
    }
    
    // 生成粒子平面
    private IEnumerator GenParticlePlane()
    {
        PoolManager.Instance.Get<ParticlePlane>(particlePlane.key,
            new Vector3(13.75f, 0.35f, 15f),
            Quaternion.identity,
            unmovableParent);
        yield return null;
    }
    
    // 生成Tile和传送门
    private IEnumerator GenTile()
    {
        if (string.IsNullOrEmpty(mazeData))
        {
            Debug.LogError("mazeData not found!");
            yield break;
        }

        if (road == null)
        {
            Debug.LogError("Road tile is not assigned!");
            yield break;
        }

        string[] tempLines = mazeData.Split('\n');
        tempLines = new ArraySegment<string>(tempLines, 1, tempLines.Length - 2).ToArray();
        Array.Reverse(tempLines);
        
        for (int i = 0; i < height; i++)
        {
            lines[i] = tempLines[i].ToCharArray();
        }

        lines[28][0] = '<';
        lines[28][27] = '>';

        List<int> tunnels = new List<int>();
        Queue<Cell> queue = new Queue<Cell>();
        HashSet<Cell> visited = new HashSet<Cell>();

        // Unity中的坐标系
        for (int y = 28; y >= 0; y -- )
        {   
            // 设置隧道转送门
            if (lines[y][0] == '.')
            {
                SpawnPassage(y);
                tunnels.Add(y);
            }
            for (int x = 0; x < width; x++)
            {
                char c = lines[y][x];
                if (c == '.')
                {
                    Cell targetCell = _grid[x, y];
                    if (y == 28)
                    {
                        targetCell.LiteCollapse(road);
                    }
                    else
                    {
                        targetCell.Collapse(road);
                    }
                    queue.Enqueue(targetCell);
                    visited.Add(targetCell);
                }
                else if (c == '_')
                {
                    Cell targetCell = _grid[x, y];
                    targetCell.Collapse(empty);
                    queue.Enqueue(targetCell);
                    visited.Add(targetCell);
                }
                else if (c == '<')
                {
                    Cell targetCell = _grid[x, y];
                    targetCell.Collapse(rightLine);
                    queue.Enqueue(targetCell);
                    visited.Add(targetCell);
                }
                else if (c == '>')
                {
                    Cell targetCell = _grid[x, y];
                    targetCell.Collapse(leftLine);
                    queue.Enqueue(targetCell);
                    visited.Add(targetCell);
                }
            }

            yield return null;
        }
        // WFC
        int wfcStep = 0;
        while (queue.Count > 0)
        {
            var currentCell = queue.Dequeue();
            visited.Remove(currentCell);
            var pos = currentCell.GridPosition;

            foreach (var dir in Utility.GetAllDirections())
            {
                Vector2Int offset = Utility.GetOffset(dir);
                Vector2Int neighbourPos = pos + offset;

                if (!InBoundary(neighbourPos)) continue;
                Cell neighbourCell = _grid[neighbourPos.x, neighbourPos.y];
                if (neighbourCell.Collapsed) continue;

                if (UpdateNeighbour(currentCell, neighbourCell, dir))
                {
                    if (!visited.Contains(neighbourCell))
                    {
                        queue.Enqueue(neighbourCell);
                        visited.Add(neighbourCell);
                    }
                }
            }

            wfcStep++;
            if (wfcStep % 50 == 0) yield return null;
        }
    }
    
    // 辅助函数
    bool UpdateNeighbour(Cell currentCell, Cell neibourCell, Direction direction)
    {
        HashSet<Tile> validSet = new HashSet<Tile>();
        
        foreach (Tile option in currentCell.TileOptions)
        {
            Tile[] validNeighbour = option.GetByDirection(direction);
            foreach (var n in validNeighbour)
            {
                validSet.Add(n);
            }
        }

        List<Tile> newOptions = new List<Tile>();
        bool changed = false;
        
        foreach (var option in neibourCell.TileOptions)
        {
            if (validSet.Contains(option))
            {
                newOptions.Add(option);
            }
            else
            {
                changed = true;
            }
        }
        
        if (changed)
        {
            neibourCell.UpdateOption(newOptions);
        }
        return changed;
    }
    // 辅助函数2
    private bool InBoundary(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width &&
               pos.y >= 0 && pos.y < height;
    }

    private IEnumerator GenPellet()
    {   
        Gadget GetGadgetPrefab(GadgetType type)
        {
            switch (type)
            {
                case GadgetType.Giant: return gadgetGiant;
                case GadgetType.Laser: return gadgetLaser;
                case GadgetType.Beam: return gadgetBeam;
                case GadgetType.Electric: return gadgetElectric;
                case GadgetType.Fire: return gadgetFire;
                case GadgetType.Bomb: return gadgetBomb;
                case GadgetType.Tornado: return gadgetTornado;
                default: return null;
            }
        }
        if (gadgetsToSpawn != null && gadgetsToSpawn.Length > 0)
        {   
            // 两个道具的y区间
            int[] yRangeMin = { 5, 19 };
            int[] yRangeMax = { 12, 23 };
        
            for (int i = 0; i < gadgetsToSpawn.Length; i++)
            {
                GadgetType gadgetType = gadgetsToSpawn[i];
                int y = Random.Range(yRangeMin[i], yRangeMax[i] + 1);
                int x = Random.Range(7, 21);
        
                if (lines[y][x] == '.')
                {
                    Gadget g = GetGadgetPrefab(gadgetType);
                    if (g != null)
                    {
                        PoolManager.Instance.Get<Gadget>(g.key,
                            new Vector3(x, 0f, y),
                            Quaternion.identity,
                            unmovableParent);
                        lines[y][x] = 'o';
                    }
                }
                // 如果不是豆子，尝试在附近找豆子
                else
                {
                    bool placed = false;
                    for (int dx = -2; dx <= 2 && !placed; dx++)
                    {
                        for (int dy = -2; dy <= 2 && !placed; dy++)
                        {
                            int nx = x + dx;
                            int ny = y + dy;
                            if (lines[ny][nx] == '.')
                            {
                                Gadget g = GetGadgetPrefab(gadgetType);
                                if (g != null)
                                {
                                    PoolManager.Instance.Get<Gadget>(g.key,
                                        new Vector3(nx, 0f, ny),
                                        Quaternion.identity,
                                        unmovableParent);
                                    placed = true;
                                    lines[ny][nx] = 'o';
                                }
                            }
                        }
                    }
                }
            }
        }
        // 生成 PowerPellet
        if (shouldSpawnPowerPellet)
        {
            var candi = new List<int>();
            for (int x = 0; x < width; x++)
            {
                char c = lines[5][x];
                if (c == '.')
                {
                    candi.Add(x);
                }
            }

            var tarX = candi[Random.Range(0, candi.Count)];
            PoolManager.Instance.Get<PowerPellet>(powerPellet.key,
                new Vector3(tarX, 0f, 5),
                Quaternion.identity,
                unmovableParent);
            // hasPowerPellet = true;
            lines[5][tarX] = 'o';
        }
        // bool hasPowerPellet = false;
        
        
        // 生成Pellet
        for (int y = 27; y >= 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                char c = lines[y][x];
                if (c == '.')
                {
                    PoolManager.Instance.Get<Pellet>(pellet.key,
                        new Vector3(x, 0f, y),
                        Quaternion.identity,
                        unmovableParent);
                }
                else if (c == 'o')
                {
                    lines[y][x] = '.';
                }
            }

            yield return null;
        }
    }

    // 生成Router && 判断转角
    private IEnumerator GenRouter()
    {   
        // 先在最底一行做补充生成
        for (int k = 0; k < width; k++)
        {
            var relPos = new Vector3(k, 0.5f, 0);
            var worldPos = transform.position + relPos;
            var validDirs = new List<Direction>();
            foreach (var dir in Utility.GetAllDirections())
            {
                var offset = Utility.GetOffset(dir);
                var direction = new Vector3(offset.x, 0, offset.y);
                if (!Physics.Raycast(worldPos, direction, 0.6f, obstacleLayer))
                {
                    validDirs.Add(dir);
                }
            }

            if (validDirs.Count >= 2 && !Utility.IsStraight(validDirs))
            {
                var r = PoolManager.Instance.Get<Router>(router.key,
                    new Vector3(k, 0f, 0),
                    Quaternion.identity,
                    unmovableParent);
                r.validDirection = validDirs;
                // lines[0][k] = 'x';

                // if (k >= 0 && k <= 13)
                // {
                //     corners[1].Add(new Vector2Int(k, 0));
                // }
                // else
                // {
                //     corners[2].Add(new Vector2Int(k, 0));
                // }
                // corners.Add(new Vector2Int(k, 0));
            }
        }

        yield return null;

        // 其余的可以根据AsciiMap进行生成
        for (int y = 27; y >= 1; y--)
        {
            for (int x = 0; x < width; x++)
            {
                var c = lines[y][x];
                if (c == '.')
                {
                    List<Direction> validDirs = new List<Direction>();
                    foreach (Direction dir in Utility.GetAllDirections())
                    {
                        Vector2Int offset = Utility.GetOffset(dir);
                        int nx = x + offset.x;
                        int ny = y + offset.y;

                        if (InBoundary(new Vector2Int(nx, ny)) && lines[ny][nx] == '.')
                        {
                            validDirs.Add(dir);
                        }
                    }
                    // 如果4个方向有两个方向都是豆子，那么就是转角
                    if (validDirs.Count >= 2 && !Utility.IsStraight(validDirs))
                    {
                        var r = PoolManager.Instance.Get<Router>(router.key,
                                new Vector3(x, 0f, y),
                                Quaternion.identity,
                                unmovableParent);
                        r.validDirection = validDirs;
                        // lines[y][x] = 'x';

                        if (y >= 2 && y <= 12)
                        {
                            if (x >= 0 && x <= 13)
                            {
                                corners[2].Add(new Vector2Int(x, y));
                            }
                            else
                            {
                                corners[1].Add(new Vector2Int(x, y));
                            }
                        }
                        else if (y >= 13 && y <= 22)
                        {
                            if (x >= 0 && x <= 13)
                            {
                                corners[0].Add(new Vector2Int(x, y));
                            }
                            else
                            {
                                corners[3].Add(new Vector2Int(x, y));
                            }
                        }
                    }
                }
            }

            yield return null;
        }
    }
    
    // 放置一些横穿幽灵 Funky
    private IEnumerator GenCrossGhost()
    {
        for (int y = 27; y >= 0; y--)
        {
            int cnt = 0;
            for (int x = 0; x < width; x++)
            {
                char c = lines[y][x];
                if (c == '.') cnt++;
            }

            if (cnt == 26)
            {
                float pos = Random.Range(0, 100);
                // 生成Funky
                if (pos < 20)
                {
                    float st = 2;
                    int rightOrRight = Random.Range(0, 2);
                    // 在靠右边生成
                    if (rightOrRight == 1)
                    {
                        st = Random.Range(16, 18);
                    }
                    else
                    {
                        st = Random.Range(2, 5);
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        var worldSt = transform.position + new Vector3(st, 0.5f, y);
                        PoolManager.Instance.Get<GhostFunky>(ghostF.key,
                            worldSt,
                            Quaternion.identity,
                            null,
                            g => g.groupId = EventManager.FunkyGroupId);
                        st += 1.5f;
                    }

                    EventManager.FunkyGroupId++;
                }
            }

            yield return null;
        }
    }
    
    
    
    // 其余的幽灵大部分在转角处生成
    private IEnumerator GenCornerGhost()
    {
        // 采样每种幽灵的数量
        int[] counts = {
            Utility.SamplePoisson(lambdaBlinky),
            Utility.SamplePoisson(lambdaInky),
            Utility.SamplePoisson(lambdaPinky),
            Utility.SamplePoisson(lambdaClyde),
            Utility.SamplePoisson(lambdaSleepy),
            Utility.SamplePoisson(lambdaGlitchy)
        };

        // 统计非零种类
        List<int> nonZeroTypes = new List<int>();
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] > 0) nonZeroTypes.Add(i);
        }
        
        // 规范检查：至少4种不同的幽灵
        System.Action<int> forceAdd = (idx) =>
        {
            if (counts[idx] == 0)
            {
                counts[idx] = 1;
                if (!nonZeroTypes.Contains(idx))
                    nonZeroTypes.Add(idx);
            }
        };
        while (nonZeroTypes.Count < 4)
        {
            int idx = Random.Range(0, 6);
            forceAdd(idx);
        }
        
        // 展开所有幽灵实例到一个大列表
        List<int> ghostTypeQueue = new List<int>();
        for (int type = 0; type < counts.Length; type ++ )
            for (int kk = 0; kk < counts[type]; kk ++ )
                ghostTypeQueue.Add(type);
        
        // ghostTypeQueue = ghostTypeQueue.OrderBy(_ => Random.value).ToList();

        for (int i = 0; i < 4; i++)
        {   
            // Utility.Shuffle(corners[i]);
            corners[i] = corners[i].OrderBy(_ => Random.value).ToList();
        }
        
        int zoneCount = 4;
        int ghostCount = ghostTypeQueue.Count;
        int zoneIdx = 0;
        
        System.Func<int, Vector3, Quaternion, GhostBase> getSpawnFunc = (type, pos, rot) =>
        {
            switch (type)
            {
                case 0: return PoolManager.Instance.Get<GhostBlinky>(ghostB.key, pos, rot);
                case 1: return PoolManager.Instance.Get<GhostInky>(ghostI.key, pos, rot);
                case 2: return PoolManager.Instance.Get<GhostPinky>(ghostP.key, pos, rot);
                case 3: return PoolManager.Instance.Get<GhostClyde>(ghostC.key, pos, rot);
                case 4: return PoolManager.Instance.Get<GhostSleepy>(ghostS.key, pos, rot);
                case 5: return PoolManager.Instance.Get<GhostGlitchy>(ghostG.key, pos, rot);
                default: return null;
            }
        };

        for (int i = 0; i < ghostCount; i++)
        {
            int type = ghostTypeQueue[i];
            int zone = zoneIdx % zoneCount;

            // 找到可用的Corner
            Vector2? pos2d = null;
            if (corners[zone].Count > 0)
            {
                pos2d = corners[zone][0];
                corners[zone].RemoveAt(0);
            }
            else
            {
                // 该分区没了，从其他分区找
                for (int z = 0; z < zoneCount; z++)
                {
                    if (corners[z].Count > 0)
                    {
                        pos2d = corners[z][0];
                        corners[z].RemoveAt(0);
                        break;
                    }
                }
            }

            if (pos2d.HasValue)
            {
                var worldPos = transform.position + new Vector3(pos2d.Value.x, 0.5f, pos2d.Value.y);
                getSpawnFunc(type, worldPos, Quaternion.identity);
            }
            // else: 没有Corner了，跳过

            zoneIdx++;

            if (i % 5 == 0)
            {
                yield return null;
            }
        }
        
        yield return null;
    }
}