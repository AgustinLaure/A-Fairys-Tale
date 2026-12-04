using UnityEngine;

public class OnMoleShow : IEvent
{
    public Mole mole = null;
    public int moleId = 0;

    public void Set(params object[] data)
    {
        mole = data[0] as Mole;
        moleId = (int)data[1];
    }
    public void Reset()
    {
        mole = null;
        moleId = 0;
    }
}
