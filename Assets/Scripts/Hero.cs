using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]

public class Hero
{
    //Variabili della classe Hero
    [SerializeField] private string name;
    [SerializeField] private int hp;
    [SerializeField] private Stats baseStats;
    [SerializeField] private ELEMENT resistance;
    [SerializeField] private ELEMENT weakness;
    [SerializeField] private Weapon weapon;

    //Costruttore classe Hero
    public Hero(string name, int hp, Stats baseStats, ELEMENT resistance, ELEMENT weakness, Weapon weapon)
    {
        SetName(name);
        SetHp(hp);
        SetBaseStats(baseStats);
        SetResistance(resistance);
        SetWeakness(weakness);
        SetWeapon(weapon);
    }

    //Get del costruttore
    public string GetName() => name;
    public int GetHp() => hp;
    public Stats GetBaseStats() => baseStats;
    public ELEMENT GetResistance() => resistance;
    public ELEMENT GetWeakness() => weakness;
    public Weapon GetWeapon() => weapon;

    //Relativi Set dei Get
    private string SetName(string name) => this.name = name;
    private int SetHp(int hp) => this.hp = hp;
    private Stats SetBaseStats(Stats baseStats) => this.baseStats = baseStats;
    private ELEMENT SetResistance(ELEMENT resistance) => this.resistance = resistance;
    private ELEMENT SetWeakness(ELEMENT weakness) => this.weakness = weakness;
    private Weapon SetWeapon(Weapon weapon) => this.weapon = weapon;

    //Aggiunge un valore agli Hp attuali
    public void AddHp(int amount) => SetHp(GetHp() + amount);

    //Sottrae un valore agli Hp attuali
    public void TakeDamage(int damage) => AddHp(-damage);

    //Restituisce vero se gli HP sono superiori a 0 
    public bool IsAlive() => GetHp() > 0;

    //Di default una boolean restituisce vero quindi se GetHp risulta inferiore o uguale a 0
    //la variabile non può essere eseguita quindi ritornerà di conseguenza false in automatico.
    //Di Sotto la funzione con if
    // GetHp();
    // if (GetHp() > 0)
    // {
    //     return true;
    // }
    // else
    // {
    //     return false;
    // }

}
