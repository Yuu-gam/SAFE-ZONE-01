using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapManager : MonoBehaviour
{
    public GPSManager gpsManager;
    public TMP_Text mapText;
    public GameObject[] mapImage= new GameObject[4];

    private void Update()
    {
        if (GameManager.Instance.spacenum < 0 || GameManager.Instance.spacenum > 99)
        {
            mapText.text = "no signal";
        }

        else if (GameManager.Instance.spacenum == 0)
        {
            mapText.text = "signal-G";
            mapImage[0].SetActive(true);
        }
        
        else if (GameManager.Instance.spacenum == 1)
        {
            mapText.text = "signal-N";
            mapImage[1].SetActive(true);
        }

        else if (GameManager.Instance.spacenum == 2)
        {
            mapText.text = "signal-B";
            mapImage[2].SetActive(true);
        }

        else if (GameManager.Instance.spacenum == 3)
        {
            mapText.text = "signal-R";
            mapImage[3].SetActive(true);
        }
    }
}
