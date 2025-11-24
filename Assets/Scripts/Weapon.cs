using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public class Weapon
{
    //Variabili gestite dalla classe Weapon
    public enum DAMAGE_TYPE { PHYSICAL, MAGICAL }
    [SerializeField] private string name;
    [SerializeField] private DAMAGE_TYPE dmgType;
    [SerializeField] private ELEMENT elem;
    [SerializeField] private Stats bonusStats;

    //Costruttore
    public Weapon (string name, DAMAGE_TYPE dmgType, ELEMENT elem, Stats bonusStats)
    {
        SetName(name);
        SetDmgType(dmgType);
        SetElem(elem);
        SetBonusStats(bonusStats);
    }

    //Vari Get dove il segno "=>" sostituisce le {parentesi graffe}
    public string GetName() => name;
    public DAMAGE_TYPE GetDmgType() => dmgType;
    public ELEMENT GetElem() => elem;
    public Stats GetStats() => bonusStats;

    //Relativi Set dei Get
    private string SetName(string name) => this.name = name;
    private DAMAGE_TYPE SetDmgType(DAMAGE_TYPE dmgType) => this.dmgType = dmgType;
    private ELEMENT SetElem(ELEMENT elem) => this.elem = elem;
    private Stats SetBonusStats(Stats bonusStats) => this.bonusStats = bonusStats;
}
