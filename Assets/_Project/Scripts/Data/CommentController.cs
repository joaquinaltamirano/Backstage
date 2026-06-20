using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CommentController : MonoBehaviour
{
    [SerializeField]
    private Image avatarImage;

    [SerializeField]
    private TMP_Text usernameText;

    [SerializeField]
    private TMP_Text likesText;

    [SerializeField]
    private TMP_Text repliesText;

    [SerializeField]
    private TMP_Text commentText;

    public void Setup(
        CommentData data)
    {
        usernameText.text =
            data.UserName;

        commentText.text =
            data.Comment;

        likesText.text =
            data.Likes.ToString();

        repliesText.text =
            data.Replies.ToString();

        if (avatarImage != null)
        {
            avatarImage.sprite =
                data.Avatar;
        }
    }
}