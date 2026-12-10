using System.Collections;
using UnityEngine;

public class GPSManager : MonoBehaviour
{
    public static GPSManager Instance;

    public double UserLatitude;  // 위도
    public double UserLongitude; // 경도
    

    // 장소, 시작-끝 위도, 시작-끝 경도
    private double[,,] SpaceGPS = new double[4, 2, 2];

    void Awake()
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

        /*
        // 공학관
        SpaceGPS[0, 0, 0] = 37.6018320408996;
        SpaceGPS[0, 0, 1] = 37.601384077026474;
        SpaceGPS[0, 1, 0] = 126.95405990910596;
        SpaceGPS[0, 1, 1] = 126.9547821080415;

        // 미백관
        SpaceGPS[1, 0, 0] = 37.6033121297319;
        SpaceGPS[1, 0, 1] = 37.60283940788239;
        SpaceGPS[1, 1, 0] = 126.95460824117957;
        SpaceGPS[1, 1, 1] = 126.95538991962945;

        // 월해관
        SpaceGPS[2, 0, 0] = 37.60409196707935;
        SpaceGPS[2, 0, 1] = 37.60348412577691;
        SpaceGPS[2, 1, 0] = 126.95587613377928;
        SpaceGPS[2, 1, 1] = 126.95675981224217;

        // 자하관
        SpaceGPS[3, 0, 0] = 37.60124859560085;
        SpaceGPS[3, 0, 1] = 37.600807467029576;
        SpaceGPS[3, 1, 0] = 126.95392154556986;
        SpaceGPS[3, 1, 1] = 126.95484474013583;
        
        */

        // 영상 촬영용 주소


        // 우리집
        SpaceGPS[0, 0, 0] = 37.62070762700889;
        SpaceGPS[0, 0, 1] = 37.62020661970555;
        SpaceGPS[0, 1, 0] = 126.9232889246668;
        SpaceGPS[0, 1, 1] = 126.92544756782651;

        // 구파발역 
        SpaceGPS[1, 0, 0] = 37.63640765304907; // 큼
        SpaceGPS[1, 0, 1] = 37.63268861535654; // 작음
        SpaceGPS[1, 1, 0] = 126.91725990869037; // 작음
        SpaceGPS[1, 1, 1] = 126.92020958174905; // 큼

        // 충무로역
        SpaceGPS[2, 0, 0] = 37.562131528257765;
        SpaceGPS[2, 0, 1] = 37.560852459448576;
        SpaceGPS[2, 1, 0] = 126.99011342398948;
        SpaceGPS[2, 1, 1] = 126.99601035092168;

        // 연신내역
        SpaceGPS[3, 0, 0] = 37.62037342690892;
        SpaceGPS[3, 0, 1] = 37.61804314668259;
        SpaceGPS[3, 1, 0] = 126.91880968095043;
        SpaceGPS[3, 1, 1] = 126.92372238886533;


        /*
        37.562131528257765
        126.99011342398948
        37.560852459448576
        126.99601035092168
        // 데스크탑 테스트용 
        SpaceGPS[2, 0, 0] = 1;
        SpaceGPS[2, 0, 1] = -1;
        SpaceGPS[2, 1, 0] = -1;
        SpaceGPS[2, 1, 1] = 1;

        
        */

    }

    private IEnumerator Start()
    {
        
        // GPS 서비스 시작
        Input.location.Start(1f, 1f);

        // GPS 초기화 대기
        int wait = 20;

        while (Input.location.status == LocationServiceStatus.Initializing && wait > 0)
        {
            yield return new WaitForSeconds(1);
            wait--;
        }

        // 초기화 시간 초과
        if (wait <= 0)
        {
            Debug.LogError("GPS 초기화 시간 초과");
            yield break;
        }

        // GPS 오류 확인
        if (Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogError("GPS 위치 정보를 가져오지 못했습니다.");
            yield break;
        }
        
        // GPS 위치 정보 가져오기
        LocationInfo location = Input.location.lastData;

        UserLatitude = location.latitude;
        UserLongitude = location.longitude;


        Debug.Log("위도: " + UserLatitude);
        Debug.Log("경도: " + UserLongitude);

        GameManager.Instance.spacenum = -1;

        for (int i = 0; i < 4; i++)
        {
            if(UserLatitude <= SpaceGPS[i, 0, 0] && UserLongitude >= SpaceGPS[i, 1, 0])
            {
                if(UserLatitude >= SpaceGPS[i, 0, 1] && UserLongitude <= SpaceGPS[i, 1, 1])
                {
                    GameManager.Instance.spacenum = i;
                    GameManager.Instance.globalspace[i] = 1;
                    GameManager.Instance.PPupdate();
                    break;
                }
            }
        }

        Debug.Log(GameManager.Instance.spacenum);

    }
}
