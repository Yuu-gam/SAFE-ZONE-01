using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using static UnityEngine.Rendering.GPUSort;

public class BugSpawner : MonoBehaviour
{
    [SerializeField] private ARGlitchController glitchController;
    [SerializeField] private GameObject[] PF_Bug;
    ARPlaneManager arPlaneManager;
    private Camera arCamera;

    [SerializeField] private float spawnProbability = 100f;    //벌레 생성 확률
    [SerializeField] private int maxSpawn = 3;              //벌레 생성 최대 마리 수
    public int currentSpawned = 0;         //현재 생성된 벌레 마리 수
    private float checkInterval = 2.0f;     //바닥 인식 텀

    //생성할 바닥과의 거리
    private float minSpawnDistance = 0.5f;
    private float maxSpawnDistance = 3.0f;

    private Coroutine spawnRoutine;

    //형광안료종
    [SerializeField] private GameObject[] PF_InkBug;
    public static int inkBugNum;


    private void Start()
    {
        arCamera = Camera.main;
    }

    private void Awake()
    {
        arPlaneManager = FindFirstObjectByType<ARPlaneManager>();
    }

    private void OnEnable()
    {
        spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    private void OnDisable()
    {
        if(spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }
    }

    IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(checkInterval);

        while(true)
        {
            yield return wait;

            if(arPlaneManager == null)
            {
                continue;
            }

            if(arPlaneManager.trackables.count == 0 )
            {
                continue;
            }

            float rand = Random.Range(0f, 100f);
            if (rand <= spawnProbability)
            {
                ARPlane randomPlane = GetRandomPlane();
                if(randomPlane != null && currentSpawned <= maxSpawn)
                {
                    SpawnBug(randomPlane);
                }
            }
        }
    }

    ARPlane GetRandomPlane()
    {
        if (arCamera == null)
        {
            return null;
        }

        List<ARPlane> validPlanes = new List<ARPlane>();
        foreach(var plane in arPlaneManager.trackables)
        {
            //수평 바닥인지 확인
            if(plane.alignment == PlaneAlignment.HorizontalUp)
            {
                Vector3 planeCenter = plane.transform.TransformPoint(plane.center);

                //카메라와의 거리 계산
                float distance = Vector3.Distance(arCamera.transform.position, planeCenter);
                if (distance < minSpawnDistance || distance > maxSpawnDistance)
                {
                    continue; // 너무 가깝거나 멀면 패스
                }

                //카메라 시야(Viewport) 안에 있는지 확인
                Vector3 viewportPos = arCamera.WorldToViewportPoint(planeCenter);
                if (viewportPos.z > 0 &&
                    viewportPos.x >= 0.0f && viewportPos.x <= 1.0f &&
                    viewportPos.y >= 0.0f && viewportPos.y <= 1.0f)
                {
                    validPlanes.Add(plane);
                    Debug.Log("스폰 가능한 바닥 인식");
                }
            }
        }

        if(validPlanes.Count == 0)
        {
            return null;
        }

        int randInt = Random.Range(0, validPlanes.Count);
        return validPlanes[randInt];
    }

    void SpawnBug(ARPlane plane)
    {
        GameObject selectedBug = SelectBug();

        if (selectedBug == null) return;
        
        //인식된 바닥의 중심 좌표
        Vector3 spawnPosition = plane.transform.TransformPoint(plane.center);

        //벌레 생성
        GameObject spawnedBug = Instantiate(selectedBug, spawnPosition, Quaternion.identity);

        BugController movement = spawnedBug.GetComponent<BugController>();
        movement.bugSpawner = this;

        if(selectedBug == PF_Bug[0])
        {
            glitchController.TriggerGlitch();
        }
        
        currentSpawned++;
        Debug.Log("생성");
    }


    GameObject SelectBug()
    {
        int space = GameManager.Instance.spacenum;

        //프리팹이 비지 않고, space값이 0~3 사이 일 때
        if (PF_Bug != null && space < PF_Bug.Length && 0 <= space && space < 4)
        {
            if(space == 2) //형광안료종은 4개의 프리팹 중 랜덤 1택
            {
                inkBugNum = Random.Range(0, PF_InkBug.Length);
                return PF_InkBug[inkBugNum];
            }
            return PF_Bug[space];
        }
        return null;
    }
}
