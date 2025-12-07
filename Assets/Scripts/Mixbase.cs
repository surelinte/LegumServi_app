using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Mixbase
{
    public string Showname;
    public string name;
    public string card1;
    public string card2;
    public string card3;
    public string effect;
    public int time1;
    public int time2;
    public int time3;
    public int time0;
    public int sound;
}
[System.Serializable]
public class Mix
{
    public Mixbase[] data;
}