using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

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

        PPawake();


        audioSource.clip = bgm;
        audioSource.loop = true;
        audioSource.Play();
        

    }

    public void PPupdate()
    {
        PlayerPrefs.SetInt("G_space", globalspace[0]);
        PlayerPrefs.SetInt("R_space", globalspace[1]);
        PlayerPrefs.SetInt("B_space", globalspace[2]);
        PlayerPrefs.SetInt("N_space", globalspace[3]);

        PlayerPrefs.SetInt("G_bug", globalbug[0]);
        PlayerPrefs.SetInt("R_bug", globalbug[1]);
        PlayerPrefs.SetInt("B_bug", globalbug[2]);
        PlayerPrefs.SetInt("N_bug", globalbug[3]);
    }

    public void PPawake()
    {
        globalspace[0] = PlayerPrefs.GetInt("G_space");
        globalspace[1] = PlayerPrefs.GetInt("R_space");
        globalspace[2] = PlayerPrefs.GetInt("B_space");
        globalspace[3] = PlayerPrefs.GetInt("N_space");

        globalbug[0] = PlayerPrefs.GetInt("G_bug");
        globalbug[1] = PlayerPrefs.GetInt("R_bug");
        globalbug[2] = PlayerPrefs.GetInt("B_bug");
        globalbug[3] = PlayerPrefs.GetInt("N_bug");
    }



}
