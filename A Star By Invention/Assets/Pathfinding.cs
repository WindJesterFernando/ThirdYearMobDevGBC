using System.Collections.Generic;

public class Tile
{
    public int x, y;

    public bool isObstacle;

    public int shortestPathScore;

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

    static Tile startTile, endTile;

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

        startTile = map[0, 0];
        endTile = map[9, 9];

        #region Setup Obstacle Tiles

        map[0, 3].isObstacle = true;
        map[1, 3].isObstacle = true;
        map[2, 3].isObstacle = true;

        map[1, 8].isObstacle = true;
        map[2, 8].isObstacle = true;
        map[3, 8].isObstacle = true;

        for (int i = 0; i < MapSizeY - 1; i++)
        {
            map[4, i].isObstacle = true;
        }

        for (int i = 1; i < MapSizeY; i++)
        {
            map[7, i].isObstacle = true;
        }

        #endregion
    }

    static public bool DoesPathExist()
    {
        LinkedList<Tile> tilesToExplore = new LinkedList<Tile>();
        LinkedList<Tile> tilesAlreadyExplored = new LinkedList<Tile>();

        tilesToExplore.AddLast(startTile);

        #region Check if Search is Valid

        if (!TileIsValidToMoveTo(startTile.x, startTile.y))
            return false;

        if (!TileIsValidToMoveTo(endTile.x, endTile.y))
            return false;

        if (startTile == endTile)
            return true;

        #endregion

        while (true)
        {
            #region GetNeighbours

            LinkedList<Tile> newNeighbours = new LinkedList<Tile>();
            foreach (Tile t in tilesToExplore)
            {
                foreach (Tile nt in GetNeighbouringTiles(t))
                    newNeighbours.AddLast(nt);

                tilesAlreadyExplored.AddLast(t);
            }

            tilesToExplore.Clear();

            foreach (Tile nt in newNeighbours)
            {
                if (ListContainsTile(tilesAlreadyExplored, nt))
                    continue;

                if (!ListContainsTile(tilesToExplore, nt))
                    tilesToExplore.AddLast(nt);
            }

            #endregion

            #region Debug Info

            bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("number of tilesToExplore == " + tilesToExplore.Count));
            bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("number of tilesAlreadyExplored == " + tilesAlreadyExplored.Count));

            foreach (Tile t in tilesAlreadyExplored)
            {
                bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.blue));
            }

            foreach (Tile t in tilesToExplore)
            {
                bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.yellow));
                //bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilTimeHasPassed(0.15f));
            }

            bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilButtonPress(UnityEngine.KeyCode.Space));

            #endregion

            #region Exit Loop Conditions

            bool noMoreTilesToExplore = tilesToExplore.Count == 0;
            bool endHasBeenFound = ListContainsTile(tilesToExplore, endTile);

            if (noMoreTilesToExplore)
                break;
            if (endHasBeenFound)
                break;

            #endregion
        }

        return false;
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

    static public LinkedList<Tile> GetShortestPath()
    {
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

        while (true)
        {
            #region GetNeighbours

            LinkedList<NeighbouringTiles> newNeighbours = new LinkedList<NeighbouringTiles>();
            foreach (Tile t in tilesToExplore)
            {
                foreach (Tile nt in GetNeighbouringTiles(t))
                    newNeighbours.AddLast(new NeighbouringTiles(t, nt));

                tilesAlreadyExplored.AddLast(t);
            }

            tilesToExplore.Clear();

            foreach (NeighbouringTiles nt in newNeighbours)
            {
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

            // bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("number of tilesToExplore == " + tilesToExplore.Count));
            // bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("number of tilesAlreadyExplored == " + tilesAlreadyExplored.Count));

            foreach (Tile t in tilesAlreadyExplored)
            {
                bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.blue));
            }

            foreach (Tile t in tilesToExplore)
            {
                bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.yellow));
                //bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("score == " + t.shortestPathScore));
                bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilTimeHasPassed(0.15f));
            }

            //bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilButtonPress(UnityEngine.KeyCode.Space));

            #endregion

            #region Exit Loop Conditions

            bool noMoreTilesToExplore = tilesToExplore.Count == 0;
            bool endHasBeenFound = ListContainsTile(tilesToExplore, endTile);

            if (noMoreTilesToExplore)
                break;
            if (endHasBeenFound)
            {
                #region Get Shortest Path

                LinkedList<Tile> shortestPath = new LinkedList<Tile>();

                UnityEngine.Debug.Log("end tile score == " + endTile.shortestPathScore);

                shortestPath.AddFirst(endTile);

                do
                {
                    int toLookFor = shortestPath.First.Value.shortestPathScore - 1;

                    foreach (Tile t in map)
                    {
                        if (t.shortestPathScore == toLookFor)
                        {
                            shortestPath.AddFirst(t);
                            //UnityEngine.Debug.Log(t.x + "," + t.y);
                            break;
                        }
                    }
                } while (shortestPath.First.Value != startTile);


                bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilButtonPress(UnityEngine.KeyCode.Space));

                foreach (Tile t in shortestPath)
                {
                    bootstrapper.EnqueueDebugAction(new DebugQueueTileColourChange(bootstrapper, t, UnityEngine.Color.red + UnityEngine.Color.blue));
                    //bootstrapper.EnqueueDebugAction(new DebugQueueLogMsg("score == " + t.shortestPathScore));
                    bootstrapper.EnqueueDebugAction(new DebugQueueHoldUntilTimeHasPassed(0.15f));
                }

                #endregion



                break;
            }

            #endregion
        }




        return new LinkedList<Tile>();
    }

}