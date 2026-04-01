using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class MapConfig : MonoBehaviour
{
    public MapBase[] mapList;
    public void OnHandlePlayerEnter(Collision2D collision, Vector2Int bounceDirection)
    {
        for (int i = 0; i < mapList.Length; i++)
        {
            Vector3Int cell = mapList[i].tilemap.WorldToCell(collision.GetContact(0).point);
            cell.y += bounceDirection.y;
            if (mapList[i].tilemap.HasTile(cell))
            {
                mapList[i].OnHandlePlayerEnter(collision, bounceDirection);
                break;
            }
        }
    }
}
