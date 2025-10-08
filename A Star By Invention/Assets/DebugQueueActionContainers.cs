using UnityEngine;

abstract public class DebugQueueAbstractAction
{
    public abstract bool IsDone();
    public abstract void PerformAction();
}

public class DebugQueueTileColourChange : DebugQueueAbstractAction
{
    Tile tileCoord;
    Color colour;
    Bootstrapper bootstrapper;

    public DebugQueueTileColourChange(Bootstrapper bootstrapper, Tile tileCoord, Color colour)
    {
        this.tileCoord = tileCoord;
        this.colour = colour;
        this.bootstrapper = bootstrapper;
    }

    public override bool IsDone()
    {
        return true;
    }

    public override void PerformAction()
    {
        GameObject[,] map = bootstrapper.GetComponent<Bootstrapper>().GetMap();
        GameObject tile = map[tileCoord.x, tileCoord.y];
        tile.GetComponent<SpriteRenderer>().color = colour;
    }
}

public class DebugQueueLogMsg : DebugQueueAbstractAction
{
    string msg;

    public DebugQueueLogMsg(string msg)
    {
        this.msg = msg;
    }

    public override bool IsDone()
    {
        return true;
    }

    public override void PerformAction()
    {
        Debug.Log(msg);
    }
}

public class DebugQueueHoldUntilTimeHasPassed : DebugQueueAbstractAction
{
    float timeToHold;

    public DebugQueueHoldUntilTimeHasPassed(float timeToHold)
    {
        this.timeToHold = timeToHold;
    }

    public override bool IsDone()
    {
        return (timeToHold <= 0);
    }

    public override void PerformAction()
    {
        timeToHold -= Time.deltaTime;
    }
}

public class DebugQueueHoldUntilButtonPress : DebugQueueAbstractAction
{
    KeyCode keyCode;

    public DebugQueueHoldUntilButtonPress(KeyCode keyCode)
    {
        this.keyCode = keyCode;
    }

    public override bool IsDone()
    {
        return Input.GetKeyDown(keyCode);
    }

    public override void PerformAction()
    {

    }
}
