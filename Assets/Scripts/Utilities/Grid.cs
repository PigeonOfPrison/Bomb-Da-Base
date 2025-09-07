using UnityEngine;
using System;

namespace Dolkara.Utilities
{
    public class GridMap<T>
{
    public int width { get; private set; }
    public int height { get; private set; }
    private float cellSize;
    private Vector3 originPosition;
    private T[,] gridArray;
    private TextMesh[,] debugTextArray;

    public event EventHandler<OnGridValueChangedEventArgs> OnGridValueChange;

    public class OnGridValueChangedEventArgs : EventArgs
    {
        public int x;
        public int y;
    }


    public GridMap(int width, int height, float cellSize, Vector3 originPosition, Func<GridMap<T>, int, int, T> createGridMapObject)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.originPosition = originPosition;

        gridArray = new T[width, height];
        debugTextArray = new TextMesh[width, height];

        Vector3 offsetToCentre = new(cellSize, cellSize);
        offsetToCentre *= 0.5f;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                gridArray[x, y] = createGridMapObject(this, x, y);
            }
        }

        bool showDebug = true;

        if (showDebug)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    debugTextArray[x, y] = UtilsClass.CreateWorldText(
                        gridArray[x, y]?.ToString(), null, GetWorldPosition(x, y) + offsetToCentre,
                        10, Color.black, TextAnchor.MiddleCenter
                        );

                    Debug.DrawLine(GetWorldPosition(x, y), GetWorldPosition(x, y + 1), Color.black, 100f);
                    Debug.DrawLine(GetWorldPosition(x, y), GetWorldPosition(x + 1, y), Color.black, 100f);
                }
            }
            Debug.DrawLine(GetWorldPosition(width, 0), GetWorldPosition(width, height), Color.black, 100f);
            Debug.DrawLine(GetWorldPosition(0, height), GetWorldPosition(width, height), Color.black, 100f);

            OnGridValueChange += (object sender, OnGridValueChangedEventArgs e) =>
            {
                debugTextArray[e.x, e.y].text = gridArray[e.x, e.y].ToString();
            };
        }
    }

        public int GetWidth() => width;
        public int GetHeight() => height;
        public T[,] GetGrid() => gridArray;
        public float GetCellSize() => cellSize;

    public void TriggerGridObjectChanged(int x, int y)
        {
            OnGridValueChange?.Invoke(this, new OnGridValueChangedEventArgs { x = x, y = y });
        }

    public Vector3 GetWorldPosition(int x, int y)
    {
        return new Vector3(x, y) * cellSize + originPosition;
    }

    public Vector2Int GetXY(Vector3 worldPosition)
    {
        int x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
        int y = Mathf.FloorToInt((worldPosition - originPosition).y / cellSize);

        return new Vector2Int(x, y);
    }
    public void SetGridObject(int x, int y, T val)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            gridArray[x, y] = val;
            debugTextArray[x, y].text = gridArray[x, y].ToString();
            OnGridValueChange?.Invoke(this, new OnGridValueChangedEventArgs { x = x, y = y });
        }

    }

    public void SetGridObject(Vector3 worldPosition, T val)
    {
        Vector2Int cood = GetXY(worldPosition);
        SetGridObject(cood.x, cood.y, val);
    }

    public T GetGridObject(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
            return gridArray[x, y];

        else return default(T);
    }

    public T GetGridObject(Vector3 worldPosition)
    {
        Vector2Int cood = GetXY(worldPosition);
        return GetGridObject(cood.x, cood.y);
    }

    // public void AddValue(int x, int y, T val)
    // {
    //     SetValue(x, y, GetValue(x, y) + val);
    // }

    // For HeatMap
    // public void AddValueDiamond(Vector3 worldPosition, int val, int range, int fullValueRange, int totalRange)
    // {
    //     int lowerValAmt = Mathf.RoundToInt((float)fullValueRange / totalRange);

    //     Vector2Int cood = GetXY(worldPosition);
    //     for (int x = 0; x < range; x++)
    //     {
    //         for (int y = 0; y < range - x; y++)
    //         {
    //             int radius = x + y;
    //             int amount = val;

    //             if (radius > fullValueRange)
    //                 amount -= lowerValAmt * (radius - fullValueRange);

    //             AddValue(cood.x + x, cood.y + y, amount);
    //             if(x != 0) AddValue(cood.x - x, cood.y + y, amount);
    //             if(y != 0) AddValue(cood.x + x, cood.y - y, amount);
    //             if(x!= 0 && y != 0) AddValue(cood.x - x, cood.y - y, amount);
    //         }
    //     }
    // }
}
}

