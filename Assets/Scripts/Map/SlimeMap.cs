using UnityEngine;

public class SlimeMap : MapBase
{
    public override void OnHandlePlayerEnter(RaycastHit2D collision, Vector2 bounceDirection)
    {
        CharacterPlayer.Instance.rb.linearVelocity = new Vector2(0, CharacterPlayer.Instance.rb.linearVelocity.y);
    }
}
