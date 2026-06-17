using UnityEngine;
using UnityEngine.UI;

public class EnemyMessageView : MonoBehaviour
{
    [SerializeField]
    private Image avatar;

    public void SetAvatar(Sprite sprite)
    {
        Debug.Log($"Image Ref: {avatar}");
        Debug.Log($"Sprite: {sprite}");

        if (avatar != null)
        {
            avatar.sprite = sprite;
        }
    }
}