using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayEffectFeedback : Feedback
{
    [SerializeField] private string effectname;
    public override void PlayFeedback()
    {
        EffectPlayer effect = PoolManager.Instance.Pop(effectname) as EffectPlayer;
        effect.SetPositionAndPlay(ObstacleManager.Instance.player.position);
    }

    public override void StopFeedback()
    {
        
    }
}
