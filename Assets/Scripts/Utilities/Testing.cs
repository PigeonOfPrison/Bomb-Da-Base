using UnityEngine;
using Dolkara.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine.Diagnostics;

public class Testing : MonoBehaviour
{
    GridMap<bool> grid;
    Dolkara.Utilities.Pathfinding pathfinding;
    private GridMap<StringGridObject> stringGrid;
    private void Start()
    {
        //grid = new(20, 20, 2f, new Vector3(10, 10));
        //grid.SetValue(2, 1, 50);
        //stringGrid = new GridMap<StringGridObject>(20, 10, 8, Vector3.zero, (g, x, y) => new StringGridObject(g, x, y));
        pathfinding = new(10, 10);
    }

    private void Update()
    {
        //if (Input.GetMouseButtonDown(0)) grid.AddValueDiamond(UtilsClass.GetMouseWorldPosition(), 5, 5, 1, 5);
        //if (Input.GetMouseButtonDown(1)) Debug.Log(grid.GetValue(UtilsClass.GetMouseWorldPosition()));  

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseWorldPos = UtilsClass.GetMouseWorldPosition();
            Vector2Int coods = pathfinding.GetGrid().GetXY(mouseWorldPos);

            List<Dolkara.Utilities.PathNode> path = pathfinding.FindPath(0, 0, coods.x, coods.y);
            int n = path.Count;
            if (path != null)
            {
                for (int i = 0; i < n - 1; i++)
                {
                    Debug.DrawLine(new Vector3(path[i].x, path[i].y) * 10f + Vector3.one * 5f, new Vector3(path[i + 1].x, path[i + 1].y) * 10f + Vector3.one * 5f, Color.cyan, 5f);
                }
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            Vector3 mouseWorldPos = UtilsClass.GetMouseWorldPosition();
            Vector2Int coods = pathfinding.GetGrid().GetXY(mouseWorldPos);

            pathfinding.GetNode(coods.x, coods.y).SetIsWalkable(!pathfinding.GetNode(coods.x, coods.y).isWalkable);
        }
    }

    public class StringGridObject
    {
        private GridMap<StringGridObject> grid;
        private int x;
        private int y;
        private string letters;
        private string numbers;

        public StringGridObject(GridMap<StringGridObject> grid, int x, int y)
        {
            this.grid = grid;
            this.x = x;
            this.y = y;
        }

        public void AddLetter(string letter)
        {
            letters += letter;
            grid.TriggerGridObjectChanged(x, y);
        }
        public void AddNumber(string number)
        {
            numbers = number;
            grid.TriggerGridObjectChanged(x, y);
        }

        public override string ToString()
        {
            return letters + "\n" + numbers ;
        }
    }
}