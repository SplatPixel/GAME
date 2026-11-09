
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using FMOD.Studio;

public class HolePanelManager : MonoBehaviour
{
    // Reference to the player's foam resource.
    private PlayerFoam playerFoam;

    // RawImage displaying our generated hole texture.
    private RawImage holeImage;

    [Header("Grid Settings")]

    // Number of logical tiles in the hole.
    private GameObject foamBar;

    private BarUI foamBarUI;

    // Size of our grid
    public int width = 10;
    public int height = 8;

    // Display size of each logical tile in UI units.
    public int tileSize = 48;

    // Number of artwork pixels inside each logical tile.
    // Example: 16 means each tile uses 16x16 pixels.
    public int tileResolution = 16;

    [Header("Artist Artwork")]

    // One complete image containing the exposed wiring.
    // This image is stretched across the entire grid.
    public Texture2D wireBackground;

    // Optional texture applied to foam-filled tiles.
    // This image repeats for every foam tile.
    public Texture2D foamTileTexture;

    [Header("Placeholder Colours")]

    // Used for empty tiles when no wire image is assigned.
    public Color emptyColor =
        new Color32(16, 55, 24, 255);

    // Used for foam when no foam texture is assigned.
    public Color foamColor =
        new Color32(85, 230, 91, 255);

    [Header("Foam Settings")]

    // Time between attempts to spray foam.
    public float foamSpeed = 0.05f;

    // Time between foam gravity updates.
    public float fallSpeed = 0.001f;

    // Maximum Manhattan distance allowed from the hole.
    public int maxDistance = 2;

    // Total amount of foam consumed to fill the hole.
    public float foamCost = 10f;

    [Header("Random Hole Generation")]

    // Enables random variation in the generated shape.
    public bool randomizeShape = true;

    [Header("Debug")]

    // Prevents repeating the distance warning every frame.
    public bool debugFlag = false;

    // True when the hole has been completely filled.
    public bool holeFilled = false;

    // Logical grid:
    // 0 = outside the hole
    // 1 = empty hole tile (wiring visible)
    // 2 = foam-filled tile
    private int[,] grid;

    // Texture displaying the wiring and foam.
    private Texture2D texture;

    // Timers for foam placement and gravity.
    private float foamTimer = 0f;
    private float fallTimer = 0f;

    // Counts the number of hole tiles.
    private int totalTiles = 0;

    // Counts how many tiles contain foam.
    private int filledTiles = 0;

    // Foam resource consumed per newly filled tile.
    private float unitCost;


    //somg
    private bool usestarted = false;
    [SerializeField] HoleMinigame minigame;
    [Header("Close Minigame Prompt")]
    [SerializeField] private GameObject holeCloseKey;
    [SerializeField] private GameObject holeCloseText;

    [SerializeField]
    private EventReference foamUse;
    private EventInstance usesong;    

    void Awake()
    {
        // Find the player and their foam resource.
        foamBar = GameObject.Find("MaskFoam");
        foamBarUI = foamBar.GetComponent<BarUI>();
        Debug.Log(foamBar);
        Debug.Log(foamBarUI);
        GameObject playerObject = GameObject.FindWithTag("Player");
        playerFoam = playerObject.GetComponent<PlayerFoam>();
        holeImage = transform.GetChild(0).GetComponent<RawImage>();

        if (playerObject != null)
        {
            playerFoam =
                playerObject.GetComponent<PlayerFoam>();
        }
        if (minigame == null){
            minigame = FindObjectOfType<HoleMinigame>();
        }
                

        // Get the RawImage used to display the hole.
        // IMPORTANT: HoleImage must be the first child.
        holeImage =
            transform.GetChild(0).GetComponent<RawImage>();

        // Prevent invalid grid and texture dimensions.
        width = Mathf.Max(3, width);
        height = Mathf.Max(3, height);
        tileSize = Mathf.Max(1, tileSize);
        tileResolution = Mathf.Max(1, tileResolution);

        // Create the logical grid.
        grid = new int[width, height];

        // Generate a new hole shape.
        GenerateHole();

        // Check that artist textures can be read.
        CheckTexture(wireBackground);
        CheckTexture(foamTileTexture);

        // Calculate the resolution of the final texture.
        int textureWidth = width * tileResolution;
        int textureHeight = height * tileResolution;

        // Create a runtime texture large enough
        // to hold all the artist's artwork.
        texture = new Texture2D(
            textureWidth,
            textureHeight,
            TextureFormat.RGBA32,
            false
        );

        // Keep pixel artwork sharp.
        texture.filterMode = FilterMode.Point;

        // Prevent the texture from repeating at its edges.
        texture.wrapMode = TextureWrapMode.Clamp;

        // Assign the generated texture to HoleImage.
        holeImage.texture = texture;

        // Keep the original texture colours.
        holeImage.color = Color.white;

        // Set the visible UI dimensions of the hole.
        holeImage.rectTransform.sizeDelta =
            new Vector2(
                width * tileSize,
                height * tileSize
            );

        // Draw the initial hole.
        DrawGrid();

        // Divide total foam cost among all hole tiles.
        // This ensures different hole shapes cost
        // approximately the same amount to repair.
        unitCost = totalTiles > 0
            ? foamCost / totalTiles
            : 0f;
    }

    // Check whether an artist texture is readable.
    void CheckTexture(Texture2D source)
    {
        if (source != null && !source.isReadable)
        {
            Debug.LogWarning(
                source.name +
                " needs Read/Write enabled in Import Settings."
            );
        }
    }

    // Generates an irregular, connected hole shape.
    //
    // Rows near the middle are generally wider.
    // Each row can shift horizontally or change width.
    void GenerateHole()
    {
        totalTiles = 0;
        filledTiles = 0;
        holeFilled = false;

        // Clear every tile in the grid.
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                grid[x, y] = 0;
            }
        }

        // Begin near the horizontal centre.
        float centreX = (width - 1) / 2f;

        // Store the previous row boundaries.
        int previousLeft = width / 2;
        int previousRight = width / 2;

        // Generate each horizontal row.
        for (int y = 0; y < height; y++)
        {
            // Position of this row between 0 and 1.
            float normalizedY =
                (y + 0.5f) / height;

            // Calculate an oval-like shape.
            // Middle rows are wider than edge rows.
            float ovalWidth = Mathf.Sqrt(
                Mathf.Max(
                    0f,
                    1f - Mathf.Pow(
                        normalizedY * 2f - 1f,
                        2f
                    )
                )
            );

            // Randomly shift the centre horizontally.
            if (randomizeShape)
            {
                centreX += Random.Range(-0.7f, 0.7f);
            }

            // Prevent the centre from leaving the grid.
            centreX = Mathf.Clamp(
                centreX,
                1f,
                width - 2f
            );

            // Determine how wide this row should be.
            float radius =
                0.8f + ovalWidth * (width * 0.38f);

            // Add variation to the row width.
            if (randomizeShape)
            {
                radius += Random.Range(-0.7f, 0.7f);
            }

            radius = Mathf.Max(0.5f, radius);

            // Calculate the left boundary.
            int left = Mathf.Clamp(
                Mathf.RoundToInt(centreX - radius),
                0,
                width - 1
            );

            // Calculate the right boundary.
            int right = Mathf.Clamp(
                Mathf.RoundToInt(centreX + radius),
                0,
                width - 1
            );

            // Ensure neighbouring rows connect.
            // This prevents disconnected hole sections.
            if (y > 0)
            {
                if (left > previousRight)
                {
                    left = previousRight;
                }

                if (right < previousLeft)
                {
                    right = previousLeft;
                }
            }

            // Mark each tile in this row as empty.
            for (int x = left; x <= right; x++)
            {
                grid[x, y] = 1;
                totalTiles++;
            }

            // Save boundaries for the next row.
            previousLeft = left;
            previousRight = right;
        }
    }

    void Update()
    {
        // Stop processing once the hole is repaired.
        if (holeFilled)
        {
            AudioManager.Instance.StopMusic(usesong);
            usestarted = false;
            return;
        }

        // Spray foam while holding the left mouse button.
        if (Input.GetMouseButton(0))
        {
            foamTimer += Time.deltaTime;
            if (!usestarted && minigame.isOpen){
                //Debug.Log("reached");
                usesong = RuntimeManager.CreateInstance(foamUse);
                usesong.start();
                usestarted = true;
            }            
            // Add foam at the configured interval.
            if (foamTimer >= foamSpeed)
            {
                AddFoam();
                foamTimer = 0f;
            }
        }
        // Show the close prompt only while the minigame is open.
        if (holeCloseKey != null)
        {
            holeCloseKey.SetActive(minigame != null && minigame.isOpen);
        }

        if (holeCloseText != null)
        {
            holeCloseText.SetActive(minigame != null && minigame.isOpen);
        }
        else
        {
            // Reset the placement timer when released.
            foamTimer = 0f;
            debugFlag = false;
            AudioManager.Instance.StopMusic(usesong);
            usestarted = false;
        }

        // Update foam gravity.
        fallTimer += Time.deltaTime;

        if (fallTimer >= fallSpeed)
        {
            MoveFoam();
            fallTimer = 0f;
        }

        // Check whether every hole tile contains foam.
        if (filledTiles >= totalTiles && totalTiles > 0)
        {
            holeFilled = true;

            Debug.Log("Hole filled!");
            AudioManager.Instance.StopMusic(usesong);
            usestarted = false;            

            // Correct small floating-point differences
            // in the player's remaining foam.
            if (playerFoam != null)
            {
                if (Mathf.Abs(
                    playerFoam.foam -
                    (float)(int)playerFoam.foam
                ) < 0.001f)
                {
                    playerFoam.setFoam(
                        (int)playerFoam.foam
                    );
                }
            }
        }
    }

    // Attempt to add foam where the player is aiming.
    void AddFoam()
    {
        if (playerFoam == null || playerFoam.foam <= 0)
        {
            return;
        }
        Vector2 mousePosition;
        // Get the Canvas displaying the hole.
        Canvas canvas = holeImage.canvas;

        Camera uiCamera = null;

        // Overlay Canvases do not need a camera.
        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = canvas.worldCamera;
        }

        // Convert screen mouse coordinates into
        // local coordinates inside HoleImage.
        if (!RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                holeImage.rectTransform,
                Input.mousePosition,
                uiCamera,
                out mousePosition
            ))
        {
            return;
        }

        Rect rect = holeImage.rectTransform.rect;

        // Determine horizontal tile index.
        int x = Mathf.FloorToInt(
            (mousePosition.x - rect.xMin)
            / rect.width * width
        );

        // Determine vertical tile index.
        // y = 0 represents the bottom row.
        int y = Mathf.FloorToInt(
            (mousePosition.y - rect.yMin)
            / rect.height * height
        );

        // Begin with a large distance.
        int distance = 1000;

        // Find the nearest tile belonging to the hole.
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                // Both empty and filled tiles
                // count as part of the hole.
                if (grid[i, j] != 0)
                {
                    // Manhattan distance.
                    int currentDistance =
                        Mathf.Abs(x - i) +
                        Mathf.Abs(y - j);

                    if (currentDistance < distance)
                    {
                        distance = currentDistance;
                    }
                }
            }
        }

        // Reject mouse positions too far from the hole.
        if (distance > maxDistance)
        {
            return;
        }

        debugFlag = false;

        // Reject positions outside the grid.
        if (x < 0 || x >= width ||
            y < 0 || y >= height)
        {
            return;
        }

        // Foam can only be added to empty hole tiles.
        if (grid[x, y] == 1)
        {
            // Change this tile to foam.
            grid[x, y] = 2;

            // Update the number of filled tiles.
            filledTiles++;

            // Redraw the texture.
            DrawGrid();
            playerFoam.changeFoam(-unitCost);
            foamBarUI.emitParticles(1);

            // Consume the appropriate amount of foam.
            if (playerFoam != null)
            {
                playerFoam.changeFoam(-unitCost);
            }
        }
    }

    // Move foam downward into available empty tiles.
    void MoveFoam()
    {
        bool changed = false;

        // Start above the bottom row and work upwards.
        for (int y = 1; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Only process tiles containing foam.
                if (grid[x, y] == 2)
                {
                    int targetX = x;

                    // First, try moving directly downward.
                    if (grid[x, y - 1] == 1)
                    {
                        targetX = x;
                    }

                    // Otherwise try down-left.
                    else if (x > 0 &&
                             grid[x - 1, y - 1] == 1)
                    {
                        targetX = x - 1;
                    }

                    // Otherwise try down-right.
                    else if (x < width - 1 &&
                             grid[x + 1, y - 1] == 1)
                    {
                        targetX = x + 1;
                    }

                    // No available destination.
                    else
                    {
                        continue;
                    }

                    // Fill the destination with foam.
                    grid[targetX, y - 1] = 2;

                    // Empty the previous tile.
                    grid[x, y] = 1;

                    changed = true;
                }
            }
        }

        // Redraw if any foam moved.
        if (changed)
        {
            DrawGrid();
        }
    }

    // Draws the complete hole texture.
    //
    // One continuous wire image covers the entire grid.
    // The hole shape masks out the area outside the hole.
    //
    // Foam replaces the visible wiring in filled tiles.
    void DrawGrid()
    {
        // Size of the generated artwork texture.
        int textureWidth = width * tileResolution;
        int textureHeight = height * tileResolution;

        // Visit each logical tile.
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Draw the artwork pixels inside this tile.
                for (int py = 0; py < tileResolution; py++)
                {
                    for (int px = 0; px < tileResolution; px++)
                    {
                        // Pixel position in the full texture.
                        int textureX =
                            x * tileResolution + px;

                        int textureY =
                            y * tileResolution + py;

                        // Transparent by default.
                        Color pixel = Color.clear;

                        // Outside the hole:
                        // Leave the pixel transparent.
                        if (grid[x, y] == 0)
                        {
                            pixel = Color.clear;
                        }

                        // Empty hole:
                        // Show part of the continuous wire image.
                        else if (grid[x, y] == 1)
                        {
                            pixel = emptyColor;

                            // Use artist wiring if assigned
                            // and readable.
                            if (wireBackground != null &&
                                wireBackground.isReadable)
                            {
                                // Map this pixel's position
                                // into the full wiring image.
                                int wireX = Mathf.Clamp(
                                    textureX * wireBackground.width
                                    / textureWidth,
                                    0,
                                    wireBackground.width - 1
                                );

                                int wireY = Mathf.Clamp(
                                    textureY * wireBackground.height
                                    / textureHeight,
                                    0,
                                    wireBackground.height - 1
                                );

                                // Read the corresponding pixel.
                                pixel = wireBackground.GetPixel(
                                    wireX,
                                    wireY
                                );
                            }
                        }

                        // Filled hole:
                        // Cover the wiring with foam.
                        else if (grid[x, y] == 2)
                        {
                            pixel = foamColor;

                            // Use the artist's foam texture
                            // if one has been assigned.
                            if (foamTileTexture != null &&
                                foamTileTexture.isReadable)
                            {
                                // Map local pixel coordinates
                                // into the foam tile texture.
                                //
                                // Unlike the wiring image,
                                // foam artwork repeats per tile.
                                int foamX = Mathf.Clamp(
                                    px * foamTileTexture.width
                                    / tileResolution,
                                    0,
                                    foamTileTexture.width - 1
                                );

                                int foamY = Mathf.Clamp(
                                    py * foamTileTexture.height
                                    / tileResolution,
                                    0,
                                    foamTileTexture.height - 1
                                );

                                pixel = foamTileTexture.GetPixel(
                                    foamX,
                                    foamY
                                );
                            }
                        }

                        // Write the pixel into our texture.
                        texture.SetPixel(
                            textureX,
                            textureY,
                            pixel
                        );
                    }
                }
            }
        }

        // Upload all changes to the GPU.
        texture.Apply();
    }

    void OnDestroy()
    {
        // The texture was created at runtime.
        // Destroy it when this panel is destroyed
        // to avoid leaving unused textures in memory.
        if (texture != null)
        {
            Destroy(texture);
        }
    }
}
