using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;

public class Tile
{
    public int x, y;

    public bool isObstacle;

    public int shortestPathScore;

    public float distanceToEnd;

    public Tile(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}

public class NeighbouringTiles
{
    public Tile tileExploredFrom;
    public Tile newTileFound;

    public NeighbouringTiles(Tile tileExploredFrom, Tile newTileFound)
    {
        this.tileExploredFrom = tileExploredFrom;
        this.newTileFound = newTileFound;
    }
}

static public class PathFinding
{
    static Tile[,] map;

    public const int MapSizeX = 10, MapSizeY = 10;

    static Bootstrapper bootstrapper;

    static public void Init(Bootstrapper bootstrapper)
    {
        PathFinding.bootstrapper = bootstrapper;

        #region Setup Map Tiles

        map = new Tile[PathFinding.MapSizeX, PathFinding.MapSizeY];

        for (int x = 0; x < PathFinding.MapSizeX; x++)
        {
            for (int y = 0; y < PathFinding.MapSizeY; y++)
            {
                Tile tile = new Tile(x, y);
                map[x, y] = tile;
            }
        }

        #endregion

        #region Setup Obstacle Tiles

        // map[0, 3].isObstacle = true;
        // map[1, 3].isObstacle = true;
        // map[2, 3].isObstacle = true;

        // map[1, 8].isObstacle = true;
        // map[2, 8].isObstacle = true;
        // map[3, 8].isObstacle = true;

        // for (int i = 0; i < MapSizeY - 1; i++)
        // {
        //     map[4, i].isObstacle = true;
        // }

        // for (int i = 1; i < MapSizeY; i++)
        // {
        //     if (i == 3)
        //     //if (i == 5)
        //     continue;
        //     map[7, i].isObstacle = true;
        // }



        // map[1, 4].isObstacle = true;
        // map[2, 4].isObstacle = true;
        // map[3, 4].isObstacle = true;
        // map[4, 4].isObstacle = true;

        // map[4, 4].isObstacle = true;
        // map[4, 3].isObstacle = true;
        // map[4, 2].isObstacle = true;
        // map[4, 1].isObstacle = true;




        map[1, 5].isObstacle = true;
        map[2, 5].isObstacle = true;
        map[3, 5].isObstacle = true;
        map[4, 5].isObstacle = true;

        map[5, 5].isObstacle = true;
        map[5, 4].isObstacle = true;
        map[5, 3].isObstacle = true;
        map[5, 2].isObstacle = true;



        #endregion
    }

    static public LinkedList<Tile> GetNeighbouringTiles(Tile tile)
    {
        LinkedList<Tile> neighbouringTiles = new LinkedList<Tile>();

        if (TileIsValidToMoveTo(tile.x - 1, tile.y))
            neighbouringTiles.AddLast(map[tile.x - 1, tile.y]);

        if (TileIsValidToMoveTo(tile.x + 1, tile.y))
            neighbouringTiles.AddLast(map[tile.x + 1, tile.y]);

        if (TileIsValidToMoveTo(tile.x, tile.y - 1))
            neighbouringTiles.AddLast(map[tile.x, tile.y - 1]);

        if (TileIsValidToMoveTo(tile.x, tile.y + 1))
            neighbouringTiles.AddLast(map[tile.x, tile.y + 1]);

        return neighbouringTiles;
    }

    static public bool TileIsValidToMoveTo(int x, int y)
    {
        if (x < 0)
            return false;

        if (y < 0)
            return false;

        if (x >= MapSizeX)
            return false;

        if (y >= MapSizeY)
            return false;

        if (map[x, y].isObstacle)
            return false;

        return true;
    }

    static public bool ListContainsTile(LinkedList<Tile> tiles, Tile tileToCheckFor)
    {
        foreach (Tile t in tiles)
        {
            if (t.x == tileToCheckFor.x && t.y == tileToCheckFor.y)
                return true;
        }
        return false;
    }

    static public LinkedList<Tile> GetObstacleTiles()
    {
        LinkedList<Tile> obstacleTiles = new LinkedList<Tile>();

        foreach (Tile t in map)
        {
            if (t.isObstacle)
                obstacleTiles.AddLast(t);
        }
        return obstacleTiles;
    }

    static public LinkedList<Tile> GetShortestPath(int startX, int startY, int endX, int endY)
    {
        Tile startTile = map[startX, startY];
        Tile endTile = map[endX, endY];

        LinkedList<Tile> tilesToExplore = new LinkedList<Tile>();
        LinkedList<Tile> tilesAlreadyExplored = new LinkedList<Tile>();

        tilesToExplore.AddLast(startTile);

        #region Check if Search is Valid

        if (!TileIsValidToMoveTo(startTile.x, startTile.y))
            return null;

        if (!TileIsValidToMoveTo(endTile.x, endTile.y))
            return null;

        if (startTile == endTile)
            return new LinkedList<Tile>();

        #endregion

        #region Calculate Distance to End for Each Tile

        for (int x = 0; x < PathFinding.MapSizeX; x++)
        {
            for (int y = 0; y < PathFinding.MapSizeY; y++)
            {
                float xDis = (MathF.Abs(x - endTile.x));
                float yDis = (MathF.Abs(y - endTile.y));
                map[x, y].distanceToEnd = MathF.Sqrt(xDis * xDis + yDis * yDis);
            }
        }

        #endregion

        while (true)
        {
            #region GetNeighbours

            LinkedList<NeighbouringTiles> newNeighbours = new LinkedList<NeighbouringTiles>();

            Tile toExploreFromNext = null;

            foreach (Tile t in tilesToExplore)
            {
                if (toExploreFromNext == null)
                    toExploreFromNext = t;
                else if (toExploreFromNext.distanceToEnd > t.distanceToEnd)
                    toExploreFromNext = t;
            }

            foreach (Tile nt in GetNeighbouringTiles(toExploreFromNext))
                newNeighbours.AddLast(new NeighbouringTiles(toExploreFromNext, nt));

            tilesAlreadyExplored.AddLast(toExploreFromNext);
            tilesToExplore.Remove(toExploreFromNext);

            foreach (NeighbouringTiles nt in newNeighbours)
            {
                //TODO: is there an error here? Is it possible ot find a shortest path?
                if (ListContainsTile(tilesAlreadyExplored, nt.newTileFound))
                {
                    //check if newest connection has a shorter path to tile, update if so

                    continue;
                }

                if (!ListContainsTile(tilesToExplore, nt.newTileFound))
                {
                    tilesToExplore.AddLast(nt.newTileFound);
                    nt.newTileFound.shortestPathScore = nt.tileExploredFrom.shortestPathScore + 1;
                }
            }

            #endregion

            #region Debug Info

            // foreach (Tile t in map)
            // {
            //     bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.white));
            // }

            foreach (Tile t in tilesAlreadyExplored)
            {
                bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.blue));
            }

            foreach (Tile t in tilesToExplore)
            {
                bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.yellow));
                //bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("score == " + t.shortestPathScore));
                //bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilTimeHasPassed(0.15f));
            }

            bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilTimeHasPassed(0.15f));

            //bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilButtonPress(UnityEngine.KeyCode.Space));

            #endregion

            #region Exit Loop Conditions

            bool noMoreTilesToExplore = tilesToExplore.Count == 0;
            bool endHasBeenFound = ListContainsTile(tilesToExplore, endTile);

            if (noMoreTilesToExplore)
                break;
            if (endHasBeenFound)
            {
                #region Gather Shortest Path In List

                LinkedList<Tile> shortestPath = new LinkedList<Tile>();
                shortestPath.AddFirst(endTile);

                Tile pathingTile;

                do
                {
                    pathingTile = shortestPath.First.Value;
                    int toLookFor = pathingTile.shortestPathScore - 1;

                    foreach (Tile t in GetNeighbouringTiles(pathingTile))
                    {
                        if (t.shortestPathScore == toLookFor)
                        {
                            shortestPath.AddFirst(t);
                            //UnityEngine.Debug.Log(t.x + "," + t.y + " score == " + t.shortestPathScore);
                            break;
                        }
                    }
                } while (pathingTile != startTile);

                #endregion

                return shortestPath;
            }

            #endregion

        }

        return null;
    }

}