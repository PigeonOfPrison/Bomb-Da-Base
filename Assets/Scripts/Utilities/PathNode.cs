
using System;

namespace Dolkara.Utilities
{
    public class PathNode
    {

        

        private GridMap<PathNode> grid;
        public int x;
        public int y;
        public int gCost;
        public int hCost;
        public int fCost;
        public bool isWalkable;
        public PathNode prevNode;

        public PathNode(GridMap<PathNode> grid, int x, int y)
        {
            this.grid = grid;
            this.x = x;
            this.y = y;
            isWalkable = true;
        }

        public bool SetIsWalkable(bool isWalkable)
        {
            return this.isWalkable = isWalkable;
        }

        public void CalculateFCost()
        {
            fCost = gCost + hCost;
        }

        public override string ToString()
        {
            return x + ", " + y;
        }
    }
}