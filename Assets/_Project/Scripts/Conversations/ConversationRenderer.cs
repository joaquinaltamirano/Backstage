using TMPro;
using UnityEngine;

public class
ConversationRenderer
    : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform
        content;

    [SerializeField]
    private GameObject
        enemyMessagePrefab;

    public void
    RenderConversation(
        ConversationDefinition
        conversation
    )
    {
        if (
            conversation == null
        )
        {
            Debug.LogWarning(
                "Conversation missing."
            );

            return;
        }

        if (
            conversation.Blocks
            == null
            ||
            conversation.Blocks.Count
            == 0
        )
        {
            Debug.LogWarning(
                "No blocks."
            );

            return;
        }

        ConversationBlock
            block =
            conversation
            .Blocks[0];

        foreach (
            string message
            in block
            .EnemyMessages
        )
        {
            SpawnEnemyMessage(
                message
            );
        }
    }

    private void
    SpawnEnemyMessage(
        string text
    )
    {
        GameObject obj =
            Instantiate(
                enemyMessagePrefab,
                content
            );

        TMP_Text label =
            obj.GetComponentInChildren
            <TMP_Text>();

        if (
            label != null
        )
        {
            label.text =
                text;
        }
    }
}