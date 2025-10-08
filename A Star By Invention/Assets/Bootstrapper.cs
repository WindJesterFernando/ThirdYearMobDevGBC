using System.Collections.Generic;
using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    GameObject[,] map;

    GameObject agent;

    Queue<DebugQueueAbstractAction> debugQueue;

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

        debugQueue = new Queue<DebugQueueAbstractAction>();

        LinkedList<Tile> shortestPath = PathFinding.GetShortestPath();

        if (shortestPath != null)
        {
            EnqueueDebugAction(new DebugQueueHoldUntilButtonPress(UnityEngine.KeyCode.Space));

            foreach (Tile t in shortestPath)
            {
                EnqueueDebugAction(new DebugQueueTileColourChange(this, t, UnityEngine.Color.red + UnityEngine.Color.blue));
                //bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("score == " + t.shortestPathScore));
                EnqueueDebugAction(new DebugQueueHoldUntilTimeHasPassed(0.15f));
            }
        }


    }

    public GameObject CreateMapTile(Tile tileCoord)
    {
        GameObject tile = new GameObject();
        tile.name = "tile " + tileCoord.x + "," + tileCoord.y;

        tile.AddComponent<SpriteRenderer>();
        SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("Square");

        Vector2 positionOffSet = new Vector2((PathFinding.MapSizeX / 2f - 0.5f), (PathFinding.MapSizeX / 2f - 0.5f));
        tile.transform.position = new Vector3(tileCoord.x - positionOffSet.x, tileCoord.y - positionOffSet.y, 0);

        return tile;
    }

    public void SetAgentPositionToTile(Tile tileCoord)
    {
        Vector3 tilePos = map[tileCoord.x, tileCoord.y].transform.position;
        agent.transform.position = tilePos;
    }

    public void HighlightTiles(LinkedList<Tile> tileCoords, Color color)
    {
        foreach (Tile mc in tileCoords)
        {
            map[mc.x, mc.y].GetComponent<SpriteRenderer>().color = color;
        }
    }

    void Update()
    {
        if (debugQueue.Count > 0)
        {
            DebugQueueAbstractAction abstractAction = (DebugQueueAbstractAction)debugQueue.Peek();
            abstractAction.PerformAction();

            if (abstractAction.IsDone())
                debugQueue.Dequeue();
        }
    }

    public void EnqueueDebugAction(DebugQueueAbstractAction debugQueueAbstractAction)
    {
        debugQueue.Enqueue(debugQueueAbstractAction);
    }

    public GameObject[,] GetMap()
    {
        return map;
    }

}

