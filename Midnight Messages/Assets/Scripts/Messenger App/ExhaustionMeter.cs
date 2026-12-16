using UnityEngine;


[CreateAssetMenu(menuName = "Game Data/Exhaustion Meter")]
public class ExhaustionMeter : ScriptableObject
{
    [Range(0,100)]
    private int exhaustionStatus = 0;

    public int getStatus()
    {
        return exhaustionStatus;
    }

    public void adjustExhaustion(int val)
    {
        exhaustionStatus += val;
        if(exhaustionStatus < 0)
        {
            exhaustionStatus = 0;
        }
    }

    public void setExhaustion(int val)
    {
        exhaustionStatus = val;
    }
}
