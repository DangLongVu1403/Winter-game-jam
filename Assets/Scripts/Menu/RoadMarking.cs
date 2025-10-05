using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class RoadMarking : MonoBehaviour
{
    [SerializeField] private Transform road;
    [SerializeField] private float speed = 5f;
    [SerializeField] private Transform roadMarkingPrefab;
    [SerializeField] private float spacing = 2f; 
    [SerializeField] private Transform markingsContainer;

    private Vector3 startPoint;
    private Vector3 endPoint;
    private float spawnTimer = 0f;

    void Start()
    {
        SpriteRenderer sr = road.GetComponent<SpriteRenderer>();
        float halfHeight = sr.size.y * 0.5f * road.localScale.y;
        startPoint = road.position + road.up * halfHeight;
        endPoint = road.position - road.up * halfHeight;

        if (markingsContainer == null)
        {
            GameObject go = new GameObject("MarkingsContainer");
            markingsContainer = go.transform;
            markingsContainer.localScale = Vector3.one;
        }
        fillMarking();
    }

    void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spacing / speed)
        {
            SpawnMarking();
            spawnTimer = 0f;
        }
    }

    void fillMarking()
    {
        float distance = Vector3.Distance(startPoint, endPoint);
        int count = Mathf.FloorToInt(distance / spacing);
        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPoint = startPoint + i * spacing * (endPoint - startPoint).normalized;
            Quaternion rot = Quaternion.FromToRotation(Vector3.up, road.up);
            Transform marking = Instantiate(roadMarkingPrefab, spawnPoint, rot);
            marking.SetParent(markingsContainer, true); 
            marking.localScale = roadMarkingPrefab.localScale;
            StartCoroutine(MoveMarking(marking));
        }
    }

    void SpawnMarking()
    {
        Quaternion rot = Quaternion.FromToRotation(Vector3.up, road.up);
        Transform marking = Instantiate(roadMarkingPrefab, startPoint, rot);
        marking.SetParent(markingsContainer, true);
        marking.localScale = roadMarkingPrefab.localScale;
        StartCoroutine(MoveMarking(marking));
    }

    IEnumerator MoveMarking(Transform marking)
    {
        if (marking == null) yield break;
        Vector3 dir = (endPoint - startPoint).normalized;
        float totalDist = Vector3.Distance(startPoint, endPoint);
        float traveled = 0f;

        while (marking != null && traveled < totalDist)
        {
            float step = speed * Time.deltaTime;
            marking.position += dir * step;
            traveled += step;
            yield return null;
        }

        if (marking != null) Destroy(marking.gameObject);
    }
}
