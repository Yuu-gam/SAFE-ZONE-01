using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SpaceManager : MonoBehaviour
{
    public GameObject targetObject;
    public Image targetImage;
    public Sprite[] changedSprite = new Sprite[4];
    public GameObject[] activeBurtton = new GameObject[4];

    private void Start()
    {
        for (int i = 0; i < 4; i++)
        {
            if (GameManager.Instance.globalbug[i] == 1 && GameManager.Instance.globalspace[i] == 1)
            {
                activeBurtton[i].SetActive(true);
            }
        }
    }
    public void visitSpace(int spaceIndex)
    {
        GameManager.Instance.globalbug[spaceIndex] = 1;
        GameManager.Instance.globalspace[spaceIndex] = 1;
        GameManager.Instance.PPupdate();
    }

    public void viewDiary(int diaryIndex)
    {
        if (GameManager.Instance.globalbug[diaryIndex] == 1 && GameManager.Instance.globalspace[diaryIndex] == 1)
        {
            targetObject.SetActive(true);
            targetImage.sprite = changedSprite[diaryIndex];
        }
        
    }
}
