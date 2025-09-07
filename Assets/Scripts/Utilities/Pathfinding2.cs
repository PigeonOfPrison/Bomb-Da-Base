using UnityEngine;
using Unity.Mathematics;
using System.Collections;
using Unity.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using Unity.Jobs;
using Unity.Burst;

namespace Dolkara.Utilities
{
    public class Pathfinding2 : MonoBehaviour
    {
        [SerializeField] private int gridSizeX = 20;
        [SerializeField] private int gridSizeY = 20;
        [SerializeField] private bool canGoDiagonal = false;

        private int2 gridSize;
        private const int MOVE_STRAIGHT_COST = 10;  // change to 5 and 7....smaller values will boost performance
        private const int MOVE_DIAGONAL_COST = 14;

        private void Start()
        {
            gridSize = new(gridSizeX, gridSizeY);
            //FindPath(new(0, 0), new(3, 1));
            FindPathJob findPathJob = new()
            {
                start = new(0, 0),
                end = new(19, 19),
                canGoDiagonal = canGoDiagonal,
                gridSize = new(gridSizeX, gridSizeY)
            };
            JobHandle jobHandle = findPathJob.Schedule();

            jobHandle.Complete();
        }


        [BurstCompile]
        private struct FindPathJob : IJob
        {
            public int2 start;
            public int2 end;
            public int2 gridSize;
            public bool canGoDiagonal;
            public void Execute()
            {
                //int2 gridSize = new (4, 4);
                NativeArray<PathNode2> pathNodeArray = new(gridSize.x * gridSize.y, Allocator.Temp);

                // create a seperate function to initialize the pathNodeArray
                for (int x = 0; x < gridSize.x; x++)
                {
                    for (int y = 0; y < gridSize.y; y++)
                    {
                        PathNode2 pathNode = new()
                        {
                            x = x,
                            y = y,

                            index = CalculateIndex(x, y, gridSize.x),

                            gCost = int.MaxValue,
                            hCost = CalculateDistanceCost(new int2(x, y), end),

                            isWalkable = true,
                            prevNodeIndex = -1
                        };
                        pathNode.CalculateFCost();
                        pathNodeArray[pathNode.index] = pathNode;
                    }
                }

                NativeArray<int2> offsetArray = new(8, Allocator.Temp);
                offsetArray[0] = new(-1, 0);
                offsetArray[1] = new(+1, 0);
                offsetArray[2] = new(0, +1);
                offsetArray[3] = new(0, -1);
                offsetArray[4] = new(-1, -1);
                offsetArray[5] = new(-1, +1);
                offsetArray[6] = new(+1, -1);
                offsetArray[7] = new(+1, +1);


                int endNodeIndex = CalculateIndex(end.x, end.y, gridSize.x);

                PathNode2 startNode = pathNodeArray[CalculateIndex(start.x, start.y, gridSize.x)];
                startNode.gCost = 0;
                startNode.CalculateFCost();
                pathNodeArray[startNode.index] = startNode; // since in the above 2 lines, we are modifying the values of a copy

                NativeList<int> openList = new(Allocator.Temp);
                //NativeList<int> closedList = new(Allocator.temp);
                NativeHashSet<int> closedSet = new(16, Allocator.Temp);

                openList.Add(startNode.index);

                while (openList.Length > 0)
                {
                    int currNodeIdx = GetLowestFCostNodeIndex(openList, pathNodeArray);
                    PathNode2 currNode = pathNodeArray[currNodeIdx];

                    if (currNodeIdx == endNodeIndex) break;

                    // loop to remove the currentNodeIdx from openList
                    // can be removed if I adopt a custom pq 
                    for (int i = 0; i < openList.Length; i++)
                    {
                        if (openList[i] == currNodeIdx)
                        {
                            openList.RemoveAtSwapBack(i);
                            break;
                        }
                    }

                    closedSet.Add(currNodeIdx);

                    for (int i = 0; i < (canGoDiagonal ? 8 : 4); i++)
                    {
                        int2 neighborOffset = offsetArray[i];
                        int2 neighbourPos = new(currNode.x + neighborOffset.x, currNode.y + neighborOffset.y);

                        if (!IsInsideGrid(neighbourPos, gridSize))
                            continue;

                        int neighbourIndex = CalculateIndex(neighbourPos.x, neighbourPos.y, gridSize.x);
                        PathNode2 neighbourNode = pathNodeArray[neighbourIndex];

                        if (closedSet.Contains(neighbourIndex) || !neighbourNode.isWalkable)
                            continue;

                        int2 currNodePos = new(currNode.x, currNode.y);
                        int tentativeGCost = currNode.gCost + CalculateDistanceCost(currNodePos, neighbourPos);

                        if (tentativeGCost < neighbourNode.gCost)
                        {
                            neighbourNode.prevNodeIndex = currNode.index;
                            neighbourNode.gCost = tentativeGCost;
                            neighbourNode.CalculateFCost();
                            pathNodeArray[neighbourIndex] = neighbourNode;

                            if (!openList.Contains(neighbourIndex))
                                openList.Add(neighbourIndex);
                        }
                    }
                }
                PathNode2 endNode = pathNodeArray[endNodeIndex];
                if (endNode.prevNodeIndex < 0)
                {
                    // Didn't find a path
                    // Debug.Log("No path found!");
                }
                else
                {
                    // Found a path

                    NativeList<int2> path = CalculatePath(pathNodeArray, endNode);

                    // foreach (int2 pathPos in path)
                    //     Debug.Log(pathPos);

                    path.Dispose();
                }

                pathNodeArray.Dispose();
                offsetArray.Dispose();
                openList.Dispose();
                closedSet.Dispose();
            }

            private NativeList<int2> CalculatePath(NativeArray<PathNode2> pathNodeArray, PathNode2 endNode)
            {
                if (endNode.prevNodeIndex < 0) return new NativeList<int2>(Allocator.Temp);

                NativeList<int2> path = new(Allocator.Temp);
                path.Add(new (endNode.x, endNode.y));

                PathNode2 currNode = endNode;
                while (currNode.prevNodeIndex > -1)
                {
                    PathNode2 prevNode = pathNodeArray[currNode.prevNodeIndex];
                    path.Add(new(prevNode.x, prevNode.y));
                    currNode = prevNode;
                }

                //path.Reverse();
                return path;
            }

            private bool IsInsideGrid(int2 position, int2 gridSize)
            {
                return
                    position.x >= 0 &&
                    position.x < gridSize.x &&
                    position.y >= 0 &&
                    position.y < gridSize.y;
            }

            private int CalculateIndex(int x, int y, int gridWidth)
            {
                return x + y * gridWidth;
            }

            private int CalculateDistanceCost(int2 a, int2 b)
            {
                int xDis = math.abs(a.x - b.x);
                int yDis = math.abs(a.y - b.y);
                int remaining = math.abs(xDis - yDis);

                return MOVE_DIAGONAL_COST * math.min(xDis, yDis) + MOVE_STRAIGHT_COST * remaining;
            }

            // Use more effecient algorithm
            private int GetLowestFCostNodeIndex(NativeList<int> openList, NativeArray<PathNode2> pathNodeArray)
            {
                PathNode2 ans = pathNodeArray[openList[0]];
                for (int i = 1; i < openList.Length; i++)
                {
                    PathNode2 testNode = pathNodeArray[openList[i]];
                    if (testNode.fCost < ans.fCost)
                        ans = testNode;
                }
                return ans.index;
            }



            private struct PathNode2
            {
                public int x, y;
                public int index, prevNodeIndex;

                public int gCost, hCost, fCost, jumpCost;
                public bool isWalkable;

                public void CalculateFCost()
                {
                    fCost = gCost + hCost;
                }
                public bool SetIsWalkable(bool isWalkable)
                {
                    return this.isWalkable = isWalkable;
                }
            }


        }
    }
}

