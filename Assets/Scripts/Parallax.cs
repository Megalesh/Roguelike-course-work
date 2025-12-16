using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    public GameObject cam;
    public float parallaxEffect;

    public float tileWidth;

    private List<Transform> tiles;
    private int leftIndex;
    private int rightIndex;

    private float viewZone;         
    private float lastCamX;

    private void Start()
    {
        lastCamX = cam.transform.position.x;

        tiles = new List<Transform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            tiles.Add(transform.GetChild(i));
        }
        leftIndex = 0;
        rightIndex = tiles.Count - 1;

        if (tileWidth <= 0f && tiles.Count > 0)
        {
            SpriteRenderer sr = tiles[0].GetComponent<SpriteRenderer>();
            if (sr != null)
                tileWidth = sr.bounds.size.x;
            else
                Debug.LogWarning("No SpriteRenderer found on first tile to auto-detect tileWidth");
        }

        Camera cameraComponent = cam.GetComponent<Camera>();
        if (cameraComponent != null)
        {
            float halfCameraWidth = cameraComponent.orthographicSize * cameraComponent.aspect;

            viewZone = halfCameraWidth + tileWidth * 0.5f;
        }
        else
        {
            viewZone = tileWidth;
        }
    }

    private void Update()
    {
        float deltaX = cam.transform.position.x - lastCamX;
        float moveAmount = deltaX * parallaxEffect;

        Vector3 targetPosition = new Vector3(
            transform.position.x + moveAmount,
            cam.transform.position.y + 4.4f,
            transform.position.z
        );
        transform.position = targetPosition;
        lastCamX = cam.transform.position.x;


        if (cam.transform.position.x > tiles[rightIndex].position.x - viewZone)
        {
            ScrollRight();
        }
        else if (cam.transform.position.x < tiles[leftIndex].position.x + viewZone)
        {
            ScrollLeft();
        }
    }

    private void ScrollRight()
    {
        Transform leftTile = tiles[leftIndex];
        Transform rightTile = tiles[rightIndex];
        Vector3 newPos = rightTile.position + new Vector3(tileWidth, 0, 0);
        leftTile.position = newPos;

        rightIndex = leftIndex;
        leftIndex++;
        if (leftIndex >= tiles.Count)
            leftIndex = 0;
    }

    private void ScrollLeft()
    {
        Transform rightTile = tiles[rightIndex];
        Transform leftTile = tiles[leftIndex];
        Vector3 newPos = leftTile.position - new Vector3(tileWidth, 0, 0);
        rightTile.position = newPos;

        leftIndex = rightIndex;
        rightIndex--;
        if (rightIndex < 0)
            rightIndex = tiles.Count - 1;
    }
}