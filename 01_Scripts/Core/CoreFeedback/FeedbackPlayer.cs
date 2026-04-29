using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FeedbackPlayer : MonoBehaviour
{
    [SerializeField]
    private List<Feedback> feedbackToPlayer;

    private void Awake()
    {
        feedbackToPlayer = GetComponents<Feedback>().ToList();
    }

    public void PlayeFeedback()
    {
        FinishFeedback();
        feedbackToPlayer.ForEach(f => f.PlayFeedback());
    }

    private void FinishFeedback()
    {
        feedbackToPlayer.ForEach(f => f.StopFeedback());
    }
}
