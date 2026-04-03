using System;
using System.Collections.Generic;
using UnityEngine;

public struct   Attributes  { public Die dex, ins, mig, wlp; }
public struct   Bio         { public string name, identity, theme, origin; }
public enum     Die         { D6, D8, D10, D12 }

[CreateAssetMenu(fileName = "Character", menuName = "Character", order = 0)]
public class Character : ScriptableObject 
{
    public Attributes   attributes;
    public Bio          bio;
    public Sprite       potrait;

    // Helper Methods
    public int DieToInt(Die die) => int.Parse(die.ToString().Substring(1));
}