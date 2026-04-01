using UnityEngine;

public class SlimeMap : MapBase
{
    public override void OnHandlePlayerEnter(Collision2D collision, Vector2 bounceDirection)
    {
        CharacterPlayer.Instance.rb.linearVelocity = Vector2.zero;
    }
}
