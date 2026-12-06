using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class comments : MonoBehaviour
{
    private const int MaxComments = 10;
    private const float MinCommentChance = 0.05f;
    private const float MaxCommentChance = 0.8f;

    public float n = 1f;
    public int m = 1000;
    public GameStates gameStates;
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

    private void Start()
    {
        StartCoroutine(AddCommentsOverTime());
    }

    private IEnumerator AddCommentsOverTime()
    {
        while (true)
        {
            if (n <= 0f)
            {
                Debug.LogError("The comment interval n must be greater than zero.", this);
                yield break;
            }

            if (m <= 0)
            {
                Debug.LogError("The viewer threshold m must be greater than zero.", this);
                yield break;
            }

            yield return new WaitForSeconds(n);


            float viewerProgress = Mathf.Clamp01((float)gameStates.Viewers / m);
            float chance = MinCommentChance * Mathf.Pow(
                MaxCommentChance / MinCommentChance,
                viewerProgress);
            if (Random.value < chance)
                addComment();
        }
    }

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
