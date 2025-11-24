using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[Serializable]

public struct Stats
{
    public int atk;
    public int def;
    public int res;
    public int spd;
    public int crt;
    public int aim;
    public int eva;

    //questo è il costruttore
    public Stats(int atk, int def, int res, int spd, int crt, int aim, int eva)
    {
        this.atk = atk;
        this.def = def;
        this.res = res;
        this.spd = spd;
        this.crt = crt;
        this.aim = aim;
        this.eva = eva;
    }

    //Funzione statica Sum con tutte le somme delle possibili variabili
    public static Stats Sum(Stats a, Stats b)
    {
        return new Stats
            (
                a.atk + b.atk,
                a.def + b.def,
                a.res + b.res,
                a.spd + b.spd,
                a.crt + b.crt,
                a.aim + b.aim,
                a.eva + b.eva
            );
    }
}
