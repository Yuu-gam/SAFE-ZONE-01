using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

public class DiaryManager : MonoBehaviour
{
    public int bug_index;
    public Image targetImage;
    public Sprite changedSprite;

    private void Update()
    {
        if (GameManager.Instance.globalbug[bug_index] == 1)
        {
            UnityEngine.Color color = targetImage.color;
            targetImage.sprite = changedSprite;
            color.a = 1.0f;
            targetImage.color = color;

        }
    }

}
