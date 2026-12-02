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
    private float spacing_z = 0.1f;
    private float spacing_x = 0.15f;

    private int width = 3;
    private int height = 2;

    public List<List<GridCell>> grid = new List<List<GridCell>>();

    void Start()
    {
        for (int row = 0; row < width; row++)
        {
            List<GridCell> tmp_row = new List<GridCell>();

            for (int col = 0; col < height; col++)
            {
                Vector3 offset = new Vector3(col * spacing_x, 0f, -row * spacing_z);

                GridCell cell = new GridCell
                {
                    obj = Instantiate(base_obj, transform.position + offset, Quaternion.identity, transform)
                };
                cell.script = cell.obj.GetComponent<GridSlot>();
                cell.script.handler = this;

                tmp_row.Add(cell);
            }

            grid.Add(tmp_row);
        }
    }
}