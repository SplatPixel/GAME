using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class HoleMinigame : MonoBehaviour
{

    public PlayerFoam playerFoam;
    public GameObject holePanel;
    public RawImage holeImage;

    // Size of our grid
    public int width = 10;
    public int height = 8;

    // How big each square looks
    public int tileSize = 16;

    // How fast foam is created and falls
    public float foamSpeed = 0.05f;
    public float fallSpeed = 0.001f;

    // How far the mouse can move from the hole
    public int maxDistance = 2;

    // Debug flag
    public bool debugFlag = false;

    // 0 = outside the hole
    // 1 = empty part of the hole
    // 2 = foam
    private int[,] grid;

    private Texture2D texture;

    private bool isOpen = false;
    private bool holeFilled = false;

    private float foamTimer = 0f;
    private float fallTimer = 0f;

    private int totalTiles = 0;
    private int filledTiles = 0;

    private float foamCost = 25; //set amount for now

    private float originalFoam;

    private bool neverOpened = true;
    
    void Start()
    {
        grid = new int[width, height];

        // This creates the shape of our hole.
        // Each row represents a row of square tiles.
        int[,] holeShape =
        { // Makes the hole shape in grid form.
            // Currently a 10 w x 8 h unit grid
            {0,0,1,1,1,1,0,0,0,0},
            {0,1,1,1,1,1,1,0,0,0},
            {1,1,1,1,1,1,1,1,0,0},
            {1,1,1,1,1,1,1,1,1,0},
            {1,1,1,1,1,1,1,1,1,0},
            {0,1,1,1,1,1,1,1,0,0},
            {0,0,1,1,1,1,1,0,0,0},
            {0,0,0,1,1,1,0,0,0,0}
        };

        // Copy the hole shape into our grid
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                grid[x, y] = holeShape[y, x];

                if (grid[x, y] == 1)
                {
                    totalTiles++;
                }
            }
        }

        // Create a texture to draw the square tiles
        texture = new Texture2D(width, height);

        // Keeps the pixels sharp instead of blurry
        texture.filterMode = FilterMode.Point;

        holeImage.texture = texture;

        // Make the UI the correct size
        holeImage.rectTransform.sizeDelta =
            new Vector2(width * tileSize, height * tileSize);

        DrawGrid();

        // Hide the minigame when the game starts
        holePanel.SetActive(false);

        }

    void Update()
    {
        // Do nothing if the minigame is closed
        if (isOpen == false)
        {
            return;
        }

        // Press Escape to close the minigame
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseHole();
        }

        if (holeFilled == true)
        {
            return;
        }

        // Check if the player is holding the mouse button
        if (Input.GetMouseButton(0))
        {
            foamTimer += Time.deltaTime;

            if (foamTimer >= foamSpeed)
            {
                AddFoam();

                foamTimer = 0f;
            }
        }
        else
        {
            foamTimer = 0f;
            debugFlag = false;
        }

        // Make the foam fall every few milliseconds
        fallTimer += Time.deltaTime;

        if (fallTimer >= fallSpeed)
        {
            MoveFoam();

            fallTimer = 0f;
        }

        // Check if the hole is completely filled
        if (filledTiles >= totalTiles)
        {
            holeFilled = true;

            Debug.Log("Hole filled!");
            playerFoam.setFoam(originalFoam - foamCost);
            //basically overrides all the little changes in foam that we saw during the filling minigame
            //so this way we avoid floating point numbers and we get a simple fraction taken out (25/100 for now)
        }
    }

    // Open the minigame
    public void OpenHole()
    {
        isOpen = true;
        holePanel.SetActive(true);
        if(neverOpened)
        {
            neverOpened = false;
            originalFoam = playerFoam.foam;
        }
    }

    // Close the minigame
    public void CloseHole()
    {
        isOpen = false;
        holePanel.SetActive(false);
        debugFlag = false;
    }

    // Create foam where the player clicks
    void AddFoam()
    {
        Vector2 mousePosition;

        // Find the mouse position inside our UI
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            holeImage.rectTransform,
            Input.mousePosition,
            null,
            out mousePosition
        );

        Rect rect = holeImage.rectTransform.rect;

        // Convert mouse position into a grid position
        int x = Mathf.FloorToInt(
            (mousePosition.x - rect.xMin) / rect.width * width
        );

        int y = Mathf.FloorToInt(
            (mousePosition.y - rect.yMin) / rect.height * height
        );

        // Check how far the mouse is from the hole
        int distance = 1000;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                // Both empty and filled tiles are part of the hole
                if (grid[i, j] != 0)
                {
                    int currentDistance =
                        Mathf.Abs(x - i) + Mathf.Abs(y - j);

                    if (currentDistance < distance)
                    {
                        distance = currentDistance;
                    }
                }
            }
        }

        // Trigger debug flag if the mouse is too far away
        if (distance > maxDistance)
        {
            if (debugFlag == false)
            {
                Debug.LogWarning("Mouse is too far from the hole, please point closer!");
            }

            debugFlag = true;
            return;
        }

        debugFlag = false;

        // Make sure the mouse is inside the grid using 'OR' statments
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            return;
        }

        // Only add foam to empty hole tiles
        if (grid[x, y] == 1)
        {
            grid[x, y] = 2;

            filledTiles++;

            DrawGrid();
            playerFoam.changeFoam(-(foamCost / (float)totalTiles));
        }

    }

    // Make the foam fall to empty tiles below it
    void MoveFoam()
    {
        // Start at the bottom and work upwards
        for (int y = 1; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] == 2)
                {
                    // Try moving down
                    if (grid[x, y - 1] == 1)
                    {
                        grid[x, y - 1] = 2;
                        grid[x, y] = 1;
                    }

                    // Try moving down-left
                    else if (x > 0 && grid[x - 1, y - 1] == 1)
                    {
                        grid[x - 1, y - 1] = 2;
                        grid[x, y] = 1;
                    }

                    // Try moving down-right
                    else if (x < width - 1 && grid[x + 1, y - 1] == 1)
                    {
                        grid[x + 1, y - 1] = 2;
                        grid[x, y] = 1;
                    }
                }
            }
        }

        DrawGrid();
    }

    // Draw each square tile on the screen
    void DrawGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == 0)
                {
                    // Outside the hole is transparent
                    texture.SetPixel(x, y, Color.clear);
                }
                else if (grid[x, y] == 1)
                {
                    // Empty hole tiles are dark
                    texture.SetPixel(x, y, Color.black);
                }
                else if (grid[x, y] == 2)
                {
                    // Foam tiles are white
                    texture.SetPixel(x, y, Color.white);
                }
            }
        }

        texture.Apply();
    }
}
