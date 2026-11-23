using System;
					
public class Program
{

// this is how im storing it, - indicates that the turn is counter clockwise, + indicates that it's clockwise.
    private int turn1 = -2;
    private int turn2 = -3;
    private int turn3 = 1;
    private int turn4 = -5;
    public enum Status
    {
        Starting,
        Turn1,
        Turn2,
        Turn3,
        Turn4,
        Solved,
        Failed
    }

    private Status puzzleStatus = Status.Starting;

    private int totalTurnCount = 0;
    private int amountTurnsLeft = 0;

    /// <summary>
    /// Private method so we can ust use TurnLeft/RightOnce
    /// </summary>
    /// <param name="direction">-1 for counter, 1 for non-counter</param>
    private void TurnOnce(int direction)
    {
        if (puzzleStatus == Status.Solved) {return;}

        int curTurnCount = totalTurnCount + direction;
        switch (puzzleStatus)
        {
            case Status.Starting:
                break;
            case Status.Turn1:
                break;
            case Status.Turn2:
                break;
            case Status.Turn3:
                break;
            case Status.Turn4:
                break;
            case Status.Failed:
                break;
        }
    }

    public void TurnLeftOnce() {TurnOnce(-1);}

    public void TurnRightOnce() {TurnOnce(1);}

    /// <summary>
    /// Starting Point of Unity Thing
    /// </summary>
    void Start()
    {
        
    }

    public static void Main()
    {
        
    }

}