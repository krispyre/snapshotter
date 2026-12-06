using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class comments : MonoBehaviour
{
    private const int MaxComments = 15;

    [SerializeField] private TMP_Text commentTemplate;

    private readonly List<TMP_Text> spawnedComments = new List<TMP_Text>();

    private static readonly string[] LiveStreamComments =
    {
        "That was so close!",
        "Let's gooo!",
        "What just happened?",
        "Nice move!",
        "I can't believe that worked",
        "This stream is wild",
        "Careful, they're right there!",
        "Anyone else see that?",
        "You got this!",
        "Clipped that moment",
        "The suspense is unreal",
        "Big brain play",
        "Run!",
        "That was amazing",
        "Keep going!"
    };

    public void addComment()
    {
        if (commentTemplate == null)
        {
            Debug.LogError("A comment TMP_Text template must be assigned.", this);
            return;
        }

        TMP_Text comment = Instantiate(commentTemplate, transform);
        comment.text = LiveStreamComments[Random.Range(0, LiveStreamComments.Length)];
        spawnedComments.Add(comment);

        while (spawnedComments.Count > MaxComments)
        {
            TMP_Text oldestComment = spawnedComments[0];
            spawnedComments.RemoveAt(0);
            Destroy(oldestComment.gameObject);
        }
    }
}
