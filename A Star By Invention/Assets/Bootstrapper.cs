using System.Collections.Generic;
using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    GameObject[,] map;

    GameObject agent;

    Queue<DebugQueueTileColourChange> debugQueue;

    float timeSinceLastDebugQueueTileColourChange;
    const float TimeToWaitBetweenDebugQueueTileColourChanges = 0.25f;

    int colorToUse = 0;

    void Start()
    {
        PathFinding.Init(this);

        #region Create Map Tiles

        map = new GameObject[PathFinding.MapSizeX, PathFinding.MapSizeY];

        for (int x = 0; x < PathFinding.MapSizeX; x++)
        {
            for (int y = 0; y < PathFinding.MapSizeY; y++)
            {
                GameObject tile;
                tile = CreateMapTile(new Tile(x, y));
                map[x, y] = tile;
            }
        }

        #endregion

        HighlightTiles(PathFinding.GetObstacleTiles(), UnityEngine.Color.gray);

        #region Create Agent

        agent = new GameObject();

        agent.name = "agent";

        agent.AddComponent<SpriteRenderer>();
        SpriteRenderer sr2 = agent.GetComponent<SpriteRenderer>();
        sr2.sprite = Resources.Load<Sprite>("Triangle");
        sr2.color = Color.yellow;
        sr2.sortingOrder = 1;

        SetAgentPositionToTile(new Tile(2, 2));

        #endregion

        debugQueue = new Queue<DebugQueueTileColourChange>();

        PathFinding.DoesPathExist();

    }

    public GameObject CreateMapTile(Tile mapCoord)
    {
        GameObject tile = new GameObject();
        tile.name = "tile " + mapCoord.x + "," + mapCoord.y;

        tile.AddComponent<SpriteRenderer>();
        SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("Square");

        Vector2 positionOffSet = new Vector2((PathFinding.MapSizeX / 2f - 0.5f), (PathFinding.MapSizeX / 2f - 0.5f));
        tile.transform.position = new Vector3(mapCoord.x - positionOffSet.x, mapCoord.y - positionOffSet.y, 0);

        return tile;
    }

    public void SetAgentPositionToTile(Tile mapCoord)
    {
        Vector3 tilePos = map[mapCoord.x, mapCoord.y].transform.position;
        agent.transform.position = tilePos;
    }

    public void HighlightTiles(LinkedList<Tile> mapCoords, Color color)
    {
        foreach (Tile mc in mapCoords)
        {
            map[mc.x, mc.y].GetComponent<SpriteRenderer>().color = color;
        }
    }

    void Update()
    {
        if (debugQueue.Count > 0)
        {
            timeSinceLastDebugQueueTileColourChange -= Time.deltaTime;

            if (timeSinceLastDebugQueueTileColourChange <= 0)
            {
                timeSinceLastDebugQueueTileColourChange = TimeToWaitBetweenDebugQueueTileColourChanges;

                DebugQueueTileColourChange debugQueueTileColourChange = debugQueue.Dequeue();
                Tile coord = debugQueueTileColourChange.mapCoord;

                GameObject tile = map[coord.x, coord.y];
                tile.GetComponent<SpriteRenderer>().color = debugQueueTileColourChange.colour;
            }
        }
    }

    public void EnqueueVisualDebug(DebugQueueTileColourChange debugQueueTileColourChange)
    {
        debugQueue.Enqueue(debugQueueTileColourChange);
    }

    public void EnqueueTilesForDebugAnimation(LinkedList<Tile> tilesToExplore)
    {
        UnityEngine.Color color = UnityEngine.Color.green;

        if (colorToUse == 0)
            color = UnityEngine.Color.blue;

        else if (colorToUse == 1)
            color = UnityEngine.Color.red;

        else if (colorToUse == 2)
            color = UnityEngine.Color.yellow;

        else
            colorToUse = -1;

        colorToUse++;

        foreach (Tile mc in tilesToExplore)
        {
            EnqueueVisualDebug(new DebugQueueTileColourChange(mc, color));
        }
    }

    //ListContainsMapCoord
    //MapCoordIsInList
    //CheckListForSpecificMapCoord
    //DoesListOfMapCoordsContainSpecificMapCoord
}

public class DebugQueueTileColourChange
{
    public Tile mapCoord;
    public Color colour;

    public DebugQueueTileColourChange(Tile mapCoord, Color colour)
    {
        this.mapCoord = mapCoord;
        this.colour = colour;
    }
}

