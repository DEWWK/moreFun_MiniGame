public class CCell
{
    public int x, y;
    public bool filled;
    // connect的前提是有块
    public bool[] connect;
    public CCell[] neigh;
    public int? no;
    public int? group;
    public int finalX, finalY, finalW, finalH;
    public bool isRaiseHeightCandidate;
    public bool isShrinkWidthCandidate;
    public bool isJoinCandidate;
    public bool isSingleDeadEndCandidate;
    public bool isDoubleDeadEndCandidate;
    public bool isVoidTunnelCandidate;
    public bool isEdgeTunnelCandidate;
    public bool raiseHeight;
    public bool shrinkWidth;
    public bool topTunnel;
    public int singleDeadEndDir;

    public CCell()
    {
        connect = new bool[4];
        neigh = new CCell[4];
    }
}