using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class EndChecker : MonoBehaviour
{
    private int endchecker = 1;
    public GameObject targetObject;
    

    public void Start()
    {

        for (int i = 0; i < 4; i++)
        {
            if (GameManager.Instance.globalbug[i] == 0 || GameManager.Instance.globalspace[i] == 0)
            {
                endchecker = 0;
            }
        }

        if(endchecker == 1)
        {
            targetObject.SetActive(true);
        }

        

    }

    

}
