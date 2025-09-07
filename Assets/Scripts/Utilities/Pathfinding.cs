using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Dolkara.Utilities
{

    public class Pathfinding
    {
        private const int MOVE_STRAIGHT_COST = 10;
        private const int MOVE_DIAGONAL_COST = 14;
        private GridMap<PathNode> grid;
        //private HashSet<PathNode> openSet;
        private SortedSet<PathNode> openSet;
        private HashSet<PathNode> closedSet;
        float cellSize = 10f;
        Vector3 originPos = Vector3.zero;

        public Pathfinding(int width, int height)
        {
            grid = new(width, height, cellSize, originPos, (GridMap<PathNode> g, int x, int y) => new PathNode(g, x, y));
        }

        public GridMap<PathNode> GetGrid() => grid;

        public List<Vector3> FindPath(Vector3 startWorldPosition, Vector3 endWorldPosition)
        {
            Vector2Int startCood = grid.GetXY(startWorldPosition);
            Vector2Int endCood = grid.GetXY(endWorldPosition);

            List<PathNode> path = FindPath(startCood.x, startCood.y, endCood.x, endCood.y);

            if (path == null) return null;
            else
            {
                List<Vector3> vectorPath = new List<Vector3>();
                float cellSize = grid.GetCellSize();
                foreach (PathNode pathNode in path)
                    vectorPath.Add(new Vector3(pathNode.x, pathNode.y) * cellSize + 0.5f * cellSize * Vector3.one);

                return vectorPath;
            }
        }


        public List<PathNode> FindPath(int startX, int startY, int endX, int endY)
        {
            PathNode startNode = grid.GetGridObject(startX, startY);
            PathNode endNode = grid.GetGridObject(endX, endY);

            openSet = new SortedSet<PathNode>(new PathNodeComparer()) { startNode };
            closedSet = new HashSet<PathNode>();

            int width = grid.width;
            int height = grid.height;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    PathNode pathNode = grid.GetGridObject(x, y);
                    pathNode.gCost = int.MaxValue;
                    pathNode.CalculateFCost();

                    pathNode.prevNode = null;
                }
            }

            startNode.gCost = 0;
            startNode.hCost = CalculateDistanceCost(startNode, endNode);
            startNode.CalculateFCost();

            while (openSet.Count > 0)
            {
                PathNode currNode = openSet.Min;
                if (currNode == endNode)
                    return CalculatePath(endNode);

                openSet.Remove(currNode);
                closedSet.Add(currNode);

                foreach (PathNode neighbourNode in GetNeighbourList(currNode))
                {
                    if (closedSet.Contains(neighbourNode)) continue;
                    if (!neighbourNode.isWalkable)
                    {
                        closedSet.Add(neighbourNode);
                        continue;
                    }
                    int tentativeGCost = currNode.gCost + CalculateDistanceCost(currNode, neighbourNode);
                    if (tentativeGCost < neighbourNode.gCost)
                    {
                        neighbourNode.prevNode = currNode;
                        neighbourNode.gCost = tentativeGCost;
                        neighbourNode.hCost = CalculateDistanceCost(neighbourNode, endNode);
                        neighbourNode.CalculateFCost();

                        if (!openSet.Contains(neighbourNode)) openSet.Add(neighbourNode);
                    }
                }
            }

            return null;
        }

        private List<PathNode> GetNeighbourList(PathNode currNode)
        {
            List<PathNode> neighbourList = new();

            if (currNode.x - 1 >= 0)
            {
                //left
                neighbourList.Add(GetNode(currNode.x - 1, currNode.y));
                // left - down
                if (currNode.y - 1 >= 0) neighbourList.Add(GetNode(currNode.x - 1, currNode.y - 1));
                // left- up
                if (currNode.y + 1 < grid.height) neighbourList.Add(GetNode(currNode.x - 1, currNode.y + 1));
            }

            if (currNode.x + 1 < grid.width)
            {
                //Right
                neighbourList.Add(GetNode(currNode.x + 1, currNode.y));
                // right - down
                if (currNode.y - 1 >= 0) neighbourList.Add(GetNode(currNode.x + 1, currNode.y - 1));
                // right - up
                if (currNode.y + 1 < grid.height) neighbourList.Add(GetNode(currNode.x + 1, currNode.y + 1));
            }
            // Up
            if (currNode.y + 1 < grid.height) neighbourList.Add(GetNode(currNode.x, currNode.y + 1));
            // Down
            if (currNode.y - 1 >= 0) neighbourList.Add(GetNode(currNode.x, currNode.y - 1));

            return neighbourList;
        }

        public PathNode GetNode(int x, int y) {
            return grid.GetGridObject(x, y);
        }

        private List<PathNode> CalculatePath(PathNode endNode)
        {
            List<PathNode> path = new();
            path.Add(endNode);
            PathNode currNode = endNode;

            while (currNode.prevNode != null)
            {
                path.Add(currNode.prevNode);
                currNode = currNode.prevNode;
            }
            path.Reverse();

            return path;
        }

        private int CalculateDistanceCost(PathNode a, PathNode b)
        {
            int xDistance = Mathf.Abs(a.x - b.x);
            int yDistance = Mathf.Abs(a.y - b.y);
            int remaining = Mathf.Abs(xDistance - yDistance);

            return MOVE_DIAGONAL_COST * Mathf.Min(xDistance, yDistance) + MOVE_STRAIGHT_COST * remaining;
        }

        // private PathNode GetLowestFCostNode()
        // {
        //     return openSet.Min();
        // }
    }

    public class PathNodeComparer : IComparer<PathNode>
    {
        public int Compare(PathNode a, PathNode b)
        {
            int res = a.fCost.CompareTo(b.fCost);
            if (res == 0) res = a.hCost.CompareTo(b.hCost);
            if (res == 0) res = a.x.CompareTo(b.x);
            if (res == 0) res = a.y.CompareTo(b.y);
            //if (res == 0) res = x.GetHashCode().CompareTo(y.GetHashCode());
            return res;
        }
    }

}