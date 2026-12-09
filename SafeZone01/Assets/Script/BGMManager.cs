using UnityEngine;

public class BGMManager : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip bgm;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource.clip = bgm;
        audioSource.loop = false;
        audioSource.Play();
    }

    // Update is called once per frame
   
}
