using System;
using System.Collections.Generic;

public class AsciiMazeGenerator
{
    private const int UP = 0;
    private const int RIGHT = 1;
    private const int DOWN = 2;
    private const int LEFT = 3;

    private const int ROWS = 9;
    private const int COLS = 5;
    
    // cell数组
    private CCell[] cells;
    private Dictionary<int, int> tallRows;
    private Dictionary<int, int> narrowCols;
    private Random random;

    public AsciiMazeGenerator(int? seed = null)
    {
        random = seed.HasValue ? new Random(seed.Value) : new Random();
        cells = new CCell[ROWS * COLS];
        tallRows = new Dictionary<int, int>();
        narrowCols = new Dictionary<int, int>();
    }

    private int GetRandomInt(int min, int max)
    {
        return random.Next(min, max + 1);
    }

    private void Shuffle<T>(T[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            int j = GetRandomInt(0, array.Length - 1);
            T temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    private T RandomElement<T>(List<T> list)
    {
        return list.Count > 0 ? list[GetRandomInt(0, list.Count - 1)] : default(T);
    }
    // 刷新
    private void Reset()
    {
        for (int i = 0; i < ROWS * COLS; i++)
        {
            cells[i] = new CCell
            {
                x = i % COLS,   // cell x坐标  [0, COLS)
                y = i / COLS,   // cell y坐标  [0, ROWS)  从上到下
                filled = false,
                no = null,
                group = null
            };
        }
        
        // 设置相邻单元格的引用
        for (int i = 0; i < ROWS * COLS; i++)
        {
            var c = cells[i];
            if (c.x > 0) c.neigh[LEFT] = cells[i - 1];
            if (c.x < COLS - 1) c.neigh[RIGHT] = cells[i + 1];
            if (c.y > 0) c.neigh[UP] = cells[i - COLS];
            if (c.y < ROWS - 1) c.neigh[DOWN] = cells[i + COLS];
        }
        
        // 定义幽灵房间
        // int idx = 3 * COLS;
        // var cell = cells[idx];
        // cell.filled = true;
        // cell.connect[LEFT] = cell.connect[RIGHT] = cell.connect[DOWN] = true;
        //
        // idx++;
        // cell = cells[idx];
        // cell.filled = true;
        // cell.connect[LEFT] = cell.connect[DOWN] = true;
        //
        // idx += COLS - 1;
        // cell = cells[idx];
        // cell.filled = true;
        // cell.connect[LEFT] = cell.connect[UP] = cell.connect[RIGHT] = true;
        //
        // idx++;
        // cell = cells[idx];
        // cell.filled = true;
        // cell.connect[UP] = cell.connect[LEFT] = true;
    }

    private List<CCell> GetUnFilled()
    {
        var unFilled = new List<CCell>();
        // 逐列来枚举未被填充的cell
        for (int x = 0; x < COLS; x++)
        {
            for (int y = 0; y < ROWS; y++)
            {
                var c = cells[x + y * COLS];
                if (!c.filled)
                {
                    unFilled.Add(c);
                }
            }
            // 如果一列中有未填充的直接返回
            if (unFilled.Count > 0)
                break;
        }

        return unFilled;
    }
    
    // 返回该单元格在某方向是否可以生长
    private bool IsValid(CCell cell, int dir, int lastDir, int size)
    {   
        // // 玩家的的起始位置，[0, 6] [0, 7]的上下不开放
        // if (cell.y == 6 && cell.x == 0 && direction == DOWN ||
        //     cell.y == 7 && cell.x == 0 && direction == UP)
        // {
        //     return false;
        // }
        
        // size为2,并且需要判断的方向和上一次的方向相同或相反
        if (size == 2 && (dir == lastDir || (dir + 2) % 4 == lastDir))
        {
            return false;
        }

        if (cell.neigh[dir] != null && !cell.neigh[dir].filled)
        {   
            // 防止出现俄罗斯方块中的空隙现象
            // if (cell.neigh[dir].neigh[LEFT] != null && !cell.neigh[dir].neigh[LEFT].filled)
            // {
            //     return false;
            // }

            return true;
        }

        return false;
    }
    
    // 返回Cell所有可以生长的方向
    private List<int> GetValidDirs(CCell cell, int lastDir, int size)
    {
        var openDirs = new List<int>();
        for (int i = 0; i < 4; i++)
        {
            if (IsValid(cell, i, lastDir, size))
            {
                openDirs.Add(i);
            }
        }

        return openDirs;
    }
    
    // 让Cell朝dir的方向生长
    private void Connect(CCell cell, int dir)
    {
        cell.connect[dir] = true;
        cell.neigh[dir].connect[(dir + 2) % 4] = true;
        // 如果是最左边一列，朝右生长
        // 那么该Cell的LEFT也是连通的
        if (cell.x == 0 && dir == RIGHT)
        {
            cell.connect[LEFT] = true;
        }
    }
    
    // 开始进行俄罗斯方块式生成
    private void GenRandom()
    {
        int numFilled = 0;
        int numGroups = 0;
        // 可改
        var probStopGrowingAtSize = new double[] { 0, 0, 0.2, 0.5, 0.7, 1};
        
        // key是y坐标，最上面是0，最下面是ROWS - 1
        // var singleCount = new Dictionary<int, int> { { 0, 0 }, { ROWS - 1, 0 } };
        // double probTopAndBotSingleCellJoin = 0.35;
        
        // 可改
        // 长块的当前数量和数量上限
        int numLong = 0;
        int limitLong = 2;
        // 在size == 2时继续扩展的概率
        double probExtendAtSize2 = 1;
        // 在size == 3或4继续扩展的概率
        double probExtendAtSize3or4 = 0.35;

        void FillCell(CCell cell)
        {
            cell.filled = true;
            cell.no = numFilled++;
            cell.group = numGroups;
        }

        while (true)
        {   
            // 不断取左边空的cell
            var unFilledCells = GetUnFilled();
            // 如果填满，结束生成
            if (unFilledCells.Count == 0)
                break;
            
            // 从unFilledCells中随机选取用来生长的根
            var firstCell = unFilledCells[GetRandomInt(0, unFilledCells.Count - 1)];
            var centerCell = firstCell;
            FillCell(centerCell);
            
            // // 随机允许在地图顶部或底部fill单个cell,但仅限一个
            // if (iter.x < COLS - 1 && singleCount.ContainsKey(iter.y) &&
            //     random.NextDouble() <= probTopAndBotSingleCellJoin)
            // {
            //     if (singleCount[iter.y] == 0)
            //     {
            //         iter.connect[iter.y == 0 ? UP : DOWN] = true;
            //         singleCount[iter.y]++;
            //         numGroups++;
            //         continue;
            //     }
            // }
            
            // 准备开始生长
            int size = 1;
            int lastDir = -1;
            // 最近一个被填满的Cell
            CCell newCell = null;
            
            // 第一个cell在最右边
            if (firstCell.x == COLS - 1)
            {
                firstCell.connect[RIGHT] = true;
                firstCell.isRaiseHeightCandidate = true;
            }
            // 非最右边
            else
            {   
                // 最多生长5块
                // 可改
                while (size < 5)
                {
                    bool stop = false;
                    
                    // 当前生长了2块
                    if (size == 2)
                    {
                        var iter = firstCell;
                        // 如果iter和右边的块是联通的，并且右边还有空间，就可以先往右边长一个块
                        // 然后再往上或往下长一个块
                        if (iter.x > 0 && iter.connect[RIGHT] && iter.neigh[RIGHT]?.neigh[RIGHT] != null)
                        {   
                            // 准备生个L
                            if (numLong < limitLong && random.NextDouble() <= probExtendAtSize2)
                            {   
                                // 往右移两个单位
                                iter = iter.neigh[RIGHT].neigh[RIGHT];
                                var dirs = new List<int>();
                                // 看一下能否往上或往下生长
                                if (IsValid(iter, UP, lastDir, size)) 
                                    dirs.Add(UP);
                                if (IsValid(iter, DOWN, lastDir, size))
                                    dirs.Add(DOWN);

                                if (dirs.Count > 0)
                                {
                                    int selectedDir = dirs[GetRandomInt(0, dirs.Count - 1)];
                                    Connect(iter, LEFT);
                                    FillCell(iter);
                                    Connect(iter, selectedDir);
                                    FillCell(iter.neigh[selectedDir]);
                                    numLong++;
                                    size += 2;
                                    stop = true;
                                }
                            }
                        }
                    }

                    if (!stop)
                    {   
                        // 寻找所有可以生长的方向
                        var validDirs = GetValidDirs(centerCell, lastDir, size);
                        var numValidDirs = validDirs.Count;
                        
                        // 如果已经长了两块并且没有合法的方向了,我们就用最近被填充的Cell作为centerCell
                        if (numValidDirs == 0 && size == 2)
                        {
                            centerCell = newCell;
                            validDirs = GetValidDirs(centerCell, lastDir, size);
                        }

                        if (numValidDirs == 0)
                        {
                            stop = true;
                        }
                        else
                        {
                            var dir = validDirs[GetRandomInt(0, numValidDirs - 1)];
                            newCell = centerCell.neigh[dir];
                            
                            Connect(centerCell, dir);
                            FillCell(newCell);
                            size++;
                            
                            // 不要让中间那块piece(firstCell在最左边，镜像后在最中间）生长超过3个Cell
                            if (firstCell.x == 0 && size == 3)
                                stop = true;
                            
                            // 随机决定是否要停止生长
                            if (random.NextDouble() <= probStopGrowingAtSize[size])
                                stop = true;
                        }
                    }
                    
                    // 如果停止生长就让这块闭合
                    if (stop)
                    {
                        if (size == 1)
                        {
                            
                        }
                        else if (size == 2)
                        {
                            var iter = firstCell;
                            // 一个垂直的2-Cell的group,如果在最右边就把右边打通
                            if (iter.x == COLS - 1)
                            {   
                                // 如果iter是下面那一块，就变成上面那一块
                                if (iter.connect[UP])
                                    iter = iter.neigh[UP];
                                iter.connect[RIGHT] = iter.neigh[DOWN].connect[RIGHT] = true;
                            }
                        }
                        // 可改
                        else if (size == 3 || size == 4)
                        {   
                            // 有概率可以继续延申
                            if (numFilled < limitLong && firstCell.x > 0 &&
                                random.NextDouble() <= probExtendAtSize3or4)
                            {
                                var dirs = new List<int>();
                                for (int i = 0; i < 4; i++)
                                {
                                    if (centerCell.connect[i] && IsValid(centerCell.neigh[i], i, lastDir, size))
                                    {
                                        dirs.Add(i);
                                    }
                                }

                                if (dirs.Count > 0)
                                {
                                    int selectedDir = dirs[GetRandomInt(0, dirs.Count - 1)];
                                    var iter = centerCell.neigh[selectedDir];
                                    Connect(iter, selectedDir);
                                    FillCell(centerCell.neigh[selectedDir]);
                                    numLong++;
                                }
                            }
                        }

                        break;
                    }
                }
            }

            numGroups++;
        }

        SetResizeCandidates();
    }

    private void SetResizeCandidates()
    {
        for (int i = 0; i < ROWS * COLS; i++)
        {
            var c = cells[i];
            var q = c.connect;
            
            // determine if it has flexible height

            //
            // |_|
            //
            // or
            //  _
            // | |
            //
            if ((c.x == 0 || !q[LEFT]) && 
                (c.x == COLS - 1 || !q[RIGHT]) && 
                q[UP] != q[DOWN])
            {
                c.isRaiseHeightCandidate = true;
            }
            
            //  _ _
            // |_ _|
            //
            var c2 = c.neigh[RIGHT];
            if (c2 != null)
            {
                var q2 = c2.connect;
                if (((c.x == 0 || !q[LEFT]) && !q[UP] && !q[DOWN]) &&
                    ((c2.x == COLS - 1 || !q2[RIGHT]) && !q2[UP] && !q2[DOWN]))
                {
                    c.isRaiseHeightCandidate = c2.isRaiseHeightCandidate = true;
                }
            }
            
            // determine if it has flexible width

            // if cell is on the right edge with an opening to the right
            if (c.x == COLS - 1 && q[RIGHT])
            {
                c.isShrinkWidthCandidate = true;
            }
            
            //  _
            // |_
            // 
            // or
            //  _
            //  _|
            //
            if ((c.y == 0 || !q[UP]) &&
                (c.y == ROWS - 1 || !q[DOWN]) &&
                q[LEFT] != q[RIGHT])
            {
                c.isShrinkWidthCandidate = true;
            }
        }
    }
    
    // 判断一个Cell是否是一个Cross的中心
    private bool CellIsCrossCenter(CCell c)
    {
        return c.connect[UP] && c.connect[RIGHT] && c.connect[DOWN] && c.connect[LEFT];
    }
    
    // 检查函数
    // 因为启发式生成函数没有办法涉及到所有的情况
    // 因此需要去设定一些规则去规避
    // 如果没有通过检查函数就会重新生成
    private bool IsDesirable()
    {   
        // 确保右上角实心（确保接口有28格）
        var c = cells[COLS - 1]; 
        if (c.connect[UP] || c.connect[RIGHT]) return false;
        
        // 确保右下角实心
        c = cells[ROWS * COLS - 1];
        if (c.connect[DOWN] || c.connect[RIGHT]) return false;
        
        // 判断是否是一个2-Cell的水平线
        bool IsHori(int x, int y)
        {
            var q1 = cells[x + y * COLS].connect;
            var q2 = cells[x + 1 + y * COLS].connect;
            return !q1[UP] && !q1[DOWN] && (x == 0 || !q1[LEFT]) && q1[RIGHT] &&
                   !q2[UP] && !q2[DOWN] && q2[LEFT] && !q2[RIGHT];
        }
        
        // 判断是否是一个2-Cell的垂直线
        bool IsVert(int x, int y)
        {
            var q1 = cells[x + y * COLS].connect;
            var q2 = cells[x + (y + 1) * COLS].connect;
            // 特殊情况，我们可以把最右边的两个single Cell看成是2-Cell的垂直块
            if (x == COLS - 1)
            {
                return !q1[LEFT] && !q1[UP] && !q1[DOWN] &&
                       !q2[LEFT] && !q2[UP] && !q2[DOWN];
            }
            return !q1[LEFT] && !q1[RIGHT] && !q1[UP] && q1[DOWN] &&
                   !q2[LEFT] && !q2[RIGHT] && q2[UP] && !q2[DOWN];
        }
        
        for (int y = 0; y < ROWS - 1; y++)
        {
            for (int x = 0; x < COLS - 1; x++)
            {   
                // 如果出现了两个水平块和两个垂直块堆叠的情况
                if ((IsHori(x, y) && IsHori(x, y + 1)) ||
                    (IsVert(x, y) && IsVert(x + 1, y)))
                {   
                    // 如果在最左边，则不合法
                    if (x == 0)
                        return false;

                    // 合并两个 2-CCell 的块变成一个正方形块
                    cells[x + y * COLS].connect[DOWN] = true;
                    cells[x + y * COLS].connect[RIGHT] = true;
                    int g = cells[x + y * COLS].group.Value;

                    cells[x + 1 + y * COLS].connect[DOWN] = true;
                    cells[x + 1 + y * COLS].connect[LEFT] = true;
                    cells[x + 1 + y * COLS].group = g;

                    cells[x + (y + 1) * COLS].connect[UP] = true;
                    cells[x + (y + 1) * COLS].connect[RIGHT] = true;
                    cells[x + (y + 1) * COLS].group = g;

                    cells[x + 1 + (y + 1) * COLS].connect[UP] = true;
                    cells[x + 1 + (y + 1) * COLS].connect[LEFT] = true;
                    cells[x + 1 + (y + 1) * COLS].group = g;
                }
            }
        }

        if (!ChooseTallRows()) return false;
        if (!ChooseNarrowCols()) return false;

        return true;
    }
    
    // 每列要挑出一行来增加高度
    private bool ChooseTallRows()
    {
        bool CanRaiseHeight(int x, int y)
        {
            if (x == COLS - 1) return true;

            int y0;
            CCell c, c2 = null;
            for (y0 = y; y0 >= 0; y0--)
            {
                c = cells[x + y0 * COLS];
                c2 = c.neigh[RIGHT];
                if ((!c.connect[UP] || CellIsCrossCenter(c)) &&
                    (!c2.connect[UP] || CellIsCrossCenter(c2)))
                {
                    break;
                }
            }

            var candidates = new List<CCell>();
            for (; c2 != null; c2 = c2.neigh[DOWN])
            {
                if (c2.isRaiseHeightCandidate) candidates.Add(c2);

                if ((!c2.connect[DOWN] || CellIsCrossCenter(c2)) &&
                    (!c2.neigh[LEFT].connect[DOWN] || CellIsCrossCenter(c2.neigh[LEFT])))
                {
                    break;
                }
            }
            
            Shuffle(candidates.ToArray());
            foreach (var candidate in candidates)
            {
                if (CanRaiseHeight(candidate.x, candidate.y))
                {
                    candidate.raiseHeight = true;
                    tallRows[candidate.x] = candidate.y;
                    return true;
                }
            }

            return false;
        }

        for (int y = 0; y < 3; y++)
        {
            var c = cells[y * COLS];
            if (c.isRaiseHeightCandidate && CanRaiseHeight(0, y))
            {
                c.raiseHeight = true;
                tallRows[c.x] = c.y;
                return true;
            }
        }
        return false;
    }
    // 每行挑出一列缩减宽度
    private bool ChooseNarrowCols()
    {
        bool CanShrinkWidth(int x, int y)
        {
            if (y == ROWS - 1)
                return true;

            int x0;
            CCell c, c2 = null;
            for (x0 = x; x0 < COLS; x0++)
            {
                c = cells[x0 + y * COLS];
                c2 = c.neigh[DOWN];
                if ((!c.connect[RIGHT] || CellIsCrossCenter(c)) &&
                    (!c2.connect[RIGHT] || CellIsCrossCenter(c2)))
                {
                    break;
                }
            }

            var candidates = new List<CCell>();
            for (; c2 != null; c2 = c2.neigh[LEFT])
            {
                if (c2.isShrinkWidthCandidate)
                {
                    candidates.Add(c2);
                }

                if ((!c2.connect[LEFT] || CellIsCrossCenter(c2)) &&
                    (!c2.neigh[UP].connect[LEFT] || CellIsCrossCenter(c2.neigh[UP])))
                {
                    break;
                }
            }

            Shuffle(candidates.ToArray());

            foreach (var candidate in candidates)
            {
                if (CanShrinkWidth(candidate.x, candidate.y))
                {
                    candidate.shrinkWidth = true;
                    narrowCols[candidate.y] = candidate.x;
                    return true;
                }
            }

            return false;
        }

        for (int x = COLS - 1; x >= 0; x--)
        {
            var c = cells[x];
            if (c.isShrinkWidthCandidate && CanShrinkWidth(x, 0))
            {
                c.shrinkWidth = true;
                narrowCols[c.y] = c.x;
                return true;
            }
        }

        return false;
    }
    
    // 给候选变化的Cell变化大小
    private void SetUpScaleCoords()
    {
        for (int i = 0; i < ROWS * COLS; i++)
        {
            var c = cells[i];
            // 初始坐标为 x * 3
            c.finalX = c.x * 3;
            // 如果缩减宽度那一行在左边，当前的Cell.x -- 
            if (narrowCols.ContainsKey(c.y) && narrowCols[c.y] < c.x)
            {
                c.finalX--;
            }
            // 如果增加高度那一行在上面，当前的Cell.y ++ 
            c.finalY = c.y * 3;
            if (tallRows.ContainsKey(c.x) && tallRows[c.x] < c.y)
            {
                c.finalY++;
            }

            c.finalW = c.shrinkWidth ? 2 : 3;
            c.finalH = c.raiseHeight ? 4 : 3;
        }
    }

    private bool CreateTunnels()
    {
        var singleDeadEndCells = new List<CCell>();
        var topSingleDeadEndCells = new List<CCell>();
        var botSingleDeadEndCells = new List<CCell>();
        var voidTunnelCells = new List<CCell>();
        var topVoidTunnelCells = new List<CCell>();
        var botVoidTunnelCells = new List<CCell>();
        var edgeTunnelCells = new List<CCell>();
        var topEdgeTunnelCells = new List<CCell>();
        var botEdgeTunnelCells = new List<CCell>();
        // var doubleDeadEndCells = new List<CCell>();

        for (int y = 0; y < ROWS; y++)
        {   
            // 选取每一行最右边那个Cell
            var c = cells[COLS - 1 + y * COLS];
            if (c.connect[UP]) continue;

            if (c.y > 1 && c.y < ROWS - 2)
            {
                c.isEdgeTunnelCandidate = true;
                edgeTunnelCells.Add(c);
                if (c.y <= 2) topEdgeTunnelCells.Add(c);
                else if (c.y >= 5) botEdgeTunnelCells.Add(c);
            }

            bool upDead = (c.neigh[UP] == null || c.neigh[UP].connect[RIGHT]);
            bool downDead = (c.neigh[DOWN] == null || c.neigh[DOWN].connect[RIGHT]);

            if (c.connect[RIGHT])
            {
                if (upDead)
                {
                    c.isVoidTunnelCandidate = true;
                    voidTunnelCells.Add(c);
                    if (c.y <= 2) topVoidTunnelCells.Add(c);
                    else if (c.y >= 6) botEdgeTunnelCells.Add(c);
                }
            }
            else
            {
                if (c.connect[DOWN])
                    continue;

                if (upDead != downDead)
                {
                    if (!c.raiseHeight && y < ROWS - 1 && !c.neigh[LEFT].connect[LEFT])
                    {
                        singleDeadEndCells.Add(c);
                        c.isSingleDeadEndCandidate = true;
                        c.singleDeadEndDir = upDead ? UP : DOWN;
                        int offset = upDead ? 1 : 0;
                        if (c.y <= 1 + offset)
                            topSingleDeadEndCells.Add(c);
                        else if (c.y >= 5 + offset)
                            botSingleDeadEndCells.Add(c);
                    }
                }
                else if (upDead && downDead)
                {
                    if (y > 0 && y < ROWS - 1)
                    {
                        if (c.neigh[LEFT].connect[UP] && c.neigh[LEFT].connect[DOWN])
                        {
                            c.isDoubleDeadEndCandidate = true;
                            // if (c.y >= 2 && c.y <= 5)
                            //     doubleDeadEndCells.Add(c);
                        }
                    }
                }
            }
        }
        
        // 从候选者中选择隧道
        int numTunnelsDesired = random.NextDouble() <= 0.45 ? 2 : 1;

        void SelectSingleDeadEnd(CCell c)
        {
            c.connect[RIGHT] = true;
            if (c.singleDeadEndDir == UP)
                c.topTunnel = true;
            else
                c.neigh[DOWN].topTunnel = true;
        }
        
        if (numTunnelsDesired == 1)
        {
            var c = RandomElement(voidTunnelCells);
            if (c != null)
            {
                c.topTunnel = true;
            }
            else if ((c = RandomElement(singleDeadEndCells)) != null)
            {
                SelectSingleDeadEnd(c);
            }
            else if ((c = RandomElement(edgeTunnelCells)) != null)
            {
                c.topTunnel = true;
            }
            else
            {
                return false;
            }
        }
        else if (numTunnelsDesired == 2)
        {
            // var c = RandomElement(doubleDeadEndCells);
            // if (c != null)
            // {
            //     c.connect[RIGHT] = true;
            //     c.topTunnel = true;
            //     c.neigh[DOWN].topTunnel = true;
            // }
            // else
            // {
                var c = new CCell();
                // 尝试创建两个单独的隧道
                if ((c = RandomElement(topVoidTunnelCells)) != null)
                {
                    c.topTunnel = true;
                }
                else if ((c = RandomElement(topSingleDeadEndCells)) != null)
                {
                    SelectSingleDeadEnd(c);
                }
                else if ((c = RandomElement(topEdgeTunnelCells)) != null)
                {
                    c.topTunnel = true;
                }

                if ((c = RandomElement(botVoidTunnelCells)) != null)
                {
                    c.topTunnel = true;
                }
                else if ((c = RandomElement(botSingleDeadEndCells)) != null)
                {
                    SelectSingleDeadEnd(c);
                }
                else if ((c = RandomElement(botEdgeTunnelCells)) != null)
                {
                    c.topTunnel = true;
                }
            // }
        }

        // 检查是否有水平路径直接穿过地图
        for (int y = 0; y < ROWS; y++)
        {
            var c = cells[COLS - 1 + y * COLS];
            if (c.topTunnel)
            {
                bool exit = true;
                int topy = c.finalY;
                while (c.neigh[LEFT] != null)
                {
                    c = c.neigh[LEFT];
                    if (!c.connect[UP] && c.finalY == topy)
                    {
                        continue;
                    }
                    else
                    {
                        exit = false;
                        break;
                    }
                }
                if (exit)
                    return false;
            }
        }

        // 清除未使用的void tunnels
        void ReplaceGroup(int oldg, int newg)
        {
            foreach (var cell in cells)
            {
                if (cell.group == oldg)
                    cell.group = newg;
            }
        }

        foreach (var c in voidTunnelCells)
        {
            if (!c.topTunnel)
            {
                ReplaceGroup(c.group.Value, c.neigh[UP].group.Value);
                c.connect[UP] = true;
                c.neigh[UP].connect[DOWN] = true;
            }
        }


        return true;
    }
    
    private void JoinWalls()
    {
        // 随机连接墙壁到边界以增加难度
        // for (int x = 0; x < COLS; x++)
        // {
        //     var c = cells[x];
        //     if (!c.connect[LEFT] && !c.connect[RIGHT] && !c.connect[UP] &&
        //         (!c.connect[DOWN] || !c.next[DOWN].connect[DOWN]))
        //     {
        //         if ((c.next[LEFT] == null || !c.next[LEFT].connect[UP]) &&
        //             (c.next[RIGHT] != null && !c.next[RIGHT].connect[UP]))
        //         {
        //             if (!(c.next[DOWN] != null && c.next[DOWN].connect[RIGHT] && 
        //                   c.next[DOWN].next[RIGHT]?.connect[RIGHT] == true))
        //             {
        //                 c.isJoinCandidate = true;
        //                 if (random.NextDouble() <= 0.25)
        //                     c.connect[UP] = true;
        //             }
        //         }
        //     }
        // }

        // 连接到底部边界
        // for (int x = 0; x < COLS; x++)
        // {
        //     var c = cells[x + (ROWS - 1) * COLS];
        //     if (!c.connect[LEFT] && !c.connect[RIGHT] && !c.connect[DOWN] &&
        //         (!c.connect[UP] || !c.next[UP].connect[UP]))
        //     {
        //         if ((c.next[LEFT] == null || !c.next[LEFT].connect[DOWN]) &&
        //             (c.next[RIGHT] != null && !c.next[RIGHT].connect[DOWN]))
        //         {
        //             if (!(c.next[UP] != null && c.next[UP].connect[RIGHT] && 
        //                   c.next[UP].next[RIGHT]?.connect[RIGHT] == true))
        //             {
        //                 c.isJoinCandidate = true;
        //                 if (random.NextDouble() <= 0.25)
        //                     c.connect[DOWN] = true;
        //             }
        //         }
        //     }
        // }

        // 连接到右边界
        for (int y = 1; y < ROWS - 1; y++)
        {
            var c = cells[COLS - 1 + y * COLS];
            if (c.raiseHeight)
                continue;

            if (!c.connect[RIGHT] && !c.connect[UP] && !c.connect[DOWN] &&
                !c.neigh[UP].connect[RIGHT] && !c.neigh[DOWN].connect[RIGHT])
            {
                if (c.connect[LEFT])
                {
                    var c2 = c.neigh[LEFT];
                    if (!c2.connect[UP] && !c2.connect[DOWN] && !c2.connect[LEFT])
                    {
                        c.isJoinCandidate = true;
                        if (random.NextDouble() <= 0.5)
                            c.connect[RIGHT] = true;
                    }
                }
            }
        }
    }
    
    private string GetTiles()
    {
        var tiles = new List<char>();
        var tileCells = new List<CCell>();
        // 子行数：9 * 3 + 1 + 3 = 31
        int subrows = ROWS * 3 + 1 + 3;
        // 半子列数：5 * 3 - 1 + 2 - 2 = 14
        // 子列数：28
        int subcols = COLS * 3 - 1 + 2;
        int halfcols = subcols - 2;
        int fullcols = (subcols - 2) * 2;

        // 设置tiles[x, y] = tiles[-x, y] = v
        void SetTile(int x, int y, char c)
        {
            if (x < 0 || x > subcols - 1 || y < 0 || y > subrows - 1)
                return;
            x -= 2;
            // 右边原来的位置 [14, 27]  0=>12,15 1=>13,14 2=>13,14 3=>12,15  
            tiles[halfcols + x + y * fullcols] = c;
            // 左边的镜像位置 [0, 13]
            tiles[halfcols - 1 - x + y * fullcols] = c;
        }
        
        // 获取tiles[x, y]
        char GetTile(int x, int y)
        {
            if (x < 0 || x > subcols - 1 || y < 0 || y > subrows - 1)
                return '\0';
            x -= 2;
            return tiles[halfcols + x + y * fullcols];
        }
        
        // 设置Tile属于哪个Cell
        void SetTileCell(int x, int y, CCell cell)
        {
            if (x < 0 || x > subcols - 1 || y < 0 || y > subrows - 1)
                return;
            // x -= 2;
            tileCells[x + y * subcols] = cell;
        }

        CCell GetTileCell(int x, int y)
        {
            if (x < 0 || x > subcols - 1 || y < 0 || y > subrows - 1)
                return null;
            // x -= 2;
            return tileCells[x + y * subcols];
        }

        // 初始化瓦片
        for (int i = 0; i < subrows * fullcols; i++)
        {
            tiles.Add('_');
        }
        for (int i = 0; i < subrows * subcols; i++)
        {
            tileCells.Add(null);
        }

        // 遍历所有的Cell
        for (int i = 0; i < ROWS * COLS; i++)
        {
            var c = cells[i];
            for (int x0 = 0; x0 < c.finalW; x0++)
            {
                for (int y0 = 0; y0 < c.finalH; y0++)
                {
                    SetTileCell(c.finalX + x0, c.finalY + 1 + y0, c);
                }
            }
        }

        // 设置路径瓦片
        for (int y = 0; y < subrows; y++)
        {
            for (int x = 0; x < subcols; x++)
            {
                var c = GetTileCell(x, y);
                var cl = GetTileCell(x - 1, y);
                var cu = GetTileCell(x, y - 1);

                if (c != null)
                {
                    // 地图内部
                    if ((cl != null && c.group != cl.group) || // 在垂直边界
                        (cu != null && c.group != cu.group) || // 在水平边界
                        (cu == null && !c.connect[UP])) // 在顶部边界
                    {
                        SetTile(x, y, '.');
                    }
                }
                else
                {
                    // 地图外部
                    if ((cl != null && (!cl.connect[RIGHT] || GetTile(x - 1, y) == '.')) || // 在右边界
                        (cu != null && (!cu.connect[DOWN] || GetTile(x, y - 1) == '.'))) // 在底部边界
                    {
                        SetTile(x, y, '.');
                    }
                }

                // 在连接两条路径的角落
                if (GetTile(x - 1, y) == '.' && GetTile(x, y - 1) == '.' && GetTile(x - 1, y - 1) == '_')
                {
                    SetTile(x, y, '.');
                }
            }
        }

        // 扩展隧道
        for (int i = 0; i < ROWS * COLS; i++)
        {
            var c = cells[i];
            if (c.x == COLS - 1 && c.topTunnel)
            {
                int y = c.finalY + 1;
                SetTile(subcols - 1, y, '.');
                SetTile(subcols - 2, y, '.');
            }
        }

        // 填入墙壁
        for (int y = 0; y < subrows; y++)
        {
            for (int x = 0; x < subcols; x++)
            {
                // 任何与路径瓦片共享顶点的空白瓦片都应该是墙壁瓦片
                if (GetTile(x, y) != '.' && 
                    (GetTile(x - 1, y) == '.' || GetTile(x, y - 1) == '.' || 
                     GetTile(x + 1, y) == '.' || GetTile(x, y + 1) == '.' ||
                     GetTile(x - 1, y - 1) == '.' || GetTile(x + 1, y - 1) == '.' || 
                     GetTile(x + 1, y + 1) == '.' || GetTile(x - 1, y + 1) == '.'))
                {
                    SetTile(x, y, '|');
                }
            }
        }

        // // 创建幽灵门
        // SetTile(2, 12, '-');

        // 设置能量球
        // var getTopEnergizerRange = new Func<(int miny, int maxy)>(() =>
        // {
        //     int miny = 0;
        //     int maxy = subrows / 2;
        //     int x = subcols - 2;
        //     for (int y = 2; y < maxy; y++)
        //     {
        //         if (GetTile(x, y) == '.' && GetTile(x, y + 1) == '.')
        //         {
        //             miny = y + 1;
        //             break;
        //         }
        //     }
        //     maxy = Math.Min(maxy, miny + 7);
        //     for (int y = miny + 1; y < maxy; y++)
        //     {
        //         if (GetTile(x - 1, y) == '.')
        //         {
        //             maxy = y - 1;
        //             break;
        //         }
        //     }
        //     return (miny, maxy);
        // });
        //
        // var getBotEnergizerRange = new Func<(int miny, int maxy)>(() =>
        // {
        //     int miny = subrows / 2;
        //     int maxy = 0;
        //     int x = subcols - 2;
        //     for (int y = subrows - 3; y >= miny; y--)
        //     {
        //         if (GetTile(x, y) == '.' && GetTile(x, y + 1) == '.')
        //         {
        //             maxy = y;
        //             break;
        //         }
        //     }
        //     miny = Math.Max(miny, maxy - 7);
        //     for (int y = maxy - 1; y > miny; y--)
        //     {
        //         if (GetTile(x - 1, y) == '.')
        //         {
        //             miny = y + 1;
        //             break;
        //         }
        //     }
        //     return (miny, maxy);
        // });
        //
        // int energizerX = subcols - 2;
        // var topRange = getTopEnergizerRange();
        // if (topRange.miny < topRange.maxy)
        // {
        //     int y = GetRandomInt(topRange.miny, topRange.maxy);
        //     SetTile(energizerX, y, 'o');
        // }
        //
        // var botRange = getBotEnergizerRange();
        // if (botRange.miny < botRange.maxy)
        // {
        //     int y = GetRandomInt(botRange.miny, botRange.maxy);
        //     SetTile(energizerX, y, 'o');
        // }

        // 清除隧道中的豆子
        // void EraseUntilIntersection(int x, int y)
        // {
        //     while (true)
        //     {
        //         var adj = new List<(int x, int y)>();
        //         if (GetTile(x - 1, y) == '.') adj.Add((x - 1, y));
        //         if (GetTile(x + 1, y) == '.') adj.Add((x + 1, y));
        //         if (GetTile(x, y - 1) == '.') adj.Add((x, y - 1));
        //         if (GetTile(x, y + 1) == '.') adj.Add((x, y + 1));
        //
        //         if (adj.Count == 1)
        //         {
        //             SetTile(x, y, ' ');
        //             x = adj[0].x;
        //             y = adj[0].y;
        //         }
        //         else
        //         {
        //             break;
        //         }
        //     }
        // }
        //
        // int tunnelX = subcols - 1;
        // for (int y = 0; y < subrows; y++)
        // {
        //     if (GetTile(tunnelX, y) == '.')
        //     {
        //         EraseUntilIntersection(tunnelX, y);
        //     }
        // }

        // 清除起始位置的豆子
        // SetTile(1, subrows - 8, ' ');

        // 清除幽灵房间周围的豆子
        // for (int i = 0; i < 7; i++)
        // {
        //     // 从幽灵房间底部向下清除豆子
        //     int y = subrows - 14;
        //     SetTile(i, y, ' ');
        //     int j = 1;
        //     while (GetTile(i, y + j) == '.' &&
        //            GetTile(i - 1, y + j) == '|' &&
        //            GetTile(i + 1, y + j) == '|')
        //     {
        //         SetTile(i, y + j, ' ');
        //         j++;
        //     }
        //
        //     // 从幽灵房间顶部向上清除豆子
        //     y = subrows - 20;
        //     SetTile(i, y, ' ');
        //     j = 1;
        //     while (GetTile(i, y - j) == '.' &&
        //            GetTile(i - 1, y - j) == '|' &&
        //            GetTile(i + 1, y - j) == '|')
        //     {
        //         SetTile(i, y - j, ' ');
        //         j++;
        //     }
        // }
        //
        // // 清除幽灵房间侧面的豆子
        // for (int i = 0; i < 7; i++)
        // {
        //     int x = 6;
        //     int y = subrows - 14 - i;
        //     SetTile(x, y, ' ');
        //     int j = 1;
        //     while (GetTile(x + j, y) == '.' &&
        //            GetTile(x + j, y - 1) == '|' &&
        //            GetTile(x + j, y + 1) == '|')
        //     {
        //         SetTile(x + j, y, ' ');
        //         j++;
        //     }
        // }

        // // 返回瓦片字符串（顶部3行空行，底部2行空行）
        // var result = new string('_', 28) + new string('_', 28) + new string('_', 28);
        var result = new string(tiles.ToArray());
        // result += new string('_', 28) + new string('_', 28);

        return result;
    }
    
    // 试着去生成地图，并记录尝试的次数
    public string GenerateMaze()
    {
        int genCount = 0;
        while (true)
        {
            Reset();
            GenRandom();
            genCount++;

            if (!IsDesirable())
                continue;

            SetUpScaleCoords();
            JoinWalls();

            if (!CreateTunnels())
                continue;

            break;
        }

        return GetTiles();
    }
    
    // 辅助方法：将生成的字符串转换为可读的迷宫格式
    public string FormatMaze(string tiles)
    {
        const int width = 28;
        var lines = new List<string>();
        
        for (int i = 0; i < tiles.Length; i += width)
        {
            if (i + width <= tiles.Length)
            {
                lines.Add(tiles.Substring(i, width));
            }
        }
        
        return string.Join(Environment.NewLine, lines);
    }
}