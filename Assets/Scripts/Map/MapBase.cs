using UnityEngine;
using UnityEngine.Tilemaps;

public class MapBase : MonoBehaviour
{
    public Tilemap tilemap;
    public virtual void OnHandlePlayerEnter(RaycastHit2D collision, Vector2 bounceDirection) { Debug.Log("OnHandlePlayerEnter not implemented"); }
    public virtual void OnHandlePlayerExit(RaycastHit2D collision, Vector2 bounceDirection) { Debug.Log("OnHandlePlayerExit not implemented"); }
}
