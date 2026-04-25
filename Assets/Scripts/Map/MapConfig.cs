using System.Collections.Generic;
using UnityEngine;

public class MapConfig : MonoBehaviour
{
    public MapBase[] mapList;
    public Dictionary<TypeDirection, Vector2Int> bounceDirection = new Dictionary<TypeDirection, Vector2Int>()
    {
        { TypeDirection.Up, Vector2Int.up },
        { TypeDirection.Down, Vector2Int.down },
        { TypeDirection.Left, Vector2Int.left },
        { TypeDirection.Right, Vector2Int.right }
    };
    public void OnHandlePlayerEnter(RaycastHit2D collision, TypeDirection typeDirection)
    {
        for (int i = 0; i < mapList.Length; i++)
        {
            Vector3Int cell = mapList[i].tilemap.WorldToCell(collision.point);
            cell.y += bounceDirection[typeDirection].y;
            if (mapList[i].tilemap.HasTile(cell))
            {
                mapList[i].OnHandlePlayerEnter(collision, bounceDirection[typeDirection]);
                break;
            }
        }
    }
    public enum TypeDirection
    {
        Up,
        Down,
        Left,
        Right
    }
}
