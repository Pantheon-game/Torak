using System.Collections.Generic;
using UnityEngine;

public class GridCell
{
    public GameObject obj;
    public GridSlot script;
}

public class GridHandler : MonoBehaviour
{
    [SerializeField] private GameObject base_obj;
    [SerializeField] private HandManager handManager;
    private float spacing_z = 0.1f;
    private float spacing_x = 0.15f;
    public int width = 3;
    public int height = 2;

    public List<List<GridCell>> grid = new List<List<GridCell>>();

    void Start()
    {
        GlobalManager.gridHandler = this;
        for (int i = 0; i < width; i++)
        {
            List<GridCell> tmp_row = new List<GridCell>();

            for (int a = 0; a < height; a++)
            {
                Vector3 offset = new Vector3(a * spacing_x, 0f, -i * spacing_z);

                GridCell cell = new GridCell
                {
                    obj = Instantiate(base_obj, transform.position + offset, Quaternion.identity, transform)
                };
                cell.script = cell.obj.GetComponent<GridSlot>();
                cell.script.handler = this;
                cell.script.handManager = handManager;

                tmp_row.Add(cell);
            }

            grid.Add(tmp_row);
        }
    }

    public bool hasCardsPlaced()
    {
        for (int i = 0; i < width; i++)
        {
            for (int a = 0; a < height; a++)
            {
                if (grid[i][a].script.base_card != null)
                {
                    return true;
                }
            }
        }
        return false;
    }
}