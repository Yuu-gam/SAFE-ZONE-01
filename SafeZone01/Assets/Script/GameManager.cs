using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    
    public int[] globalspace = new int[4];
    public int[] globalbug = new int[4];
    public int spacenum;
    public AudioSource audioSource;
    public AudioClip bgm;

    private void Awake()
    {

        // Singleton 설정
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        
         audioSource.clip = bgm;
         audioSource.loop = true;
         audioSource.Play();
        

    }


}
