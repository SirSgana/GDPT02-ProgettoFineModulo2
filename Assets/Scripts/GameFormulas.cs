using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameFormulas
{
    //i metodi sotto esposti sostituiscono l'if con => in questo modo il codice risulta molto più pulito e leggibile.

    //Elemento in Vantaggio
    public static bool HasElementAdvantage(ELEMENT attackElement, Hero defender) => attackElement == defender.GetWeakness();

    // Elemento in svantaggio
    public static bool HasElementDisadvantage(ELEMENT attackElement, Hero defender) => attackElement == defender.GetResistance();

    //Controllo se il risultato è in Vantaggio o Svantaggio altrimenti ritorna 1f.
    public static float EvaluateElementalModifier(ELEMENT attackElement, Hero defender)
    {
        bool Vantaggio = HasElementAdvantage(attackElement, defender);
        bool Svantaggio = HasElementDisadvantage(attackElement, defender);
        float result = 1f;

        if (Vantaggio)

            result = 1.5f;

        else if (Svantaggio)

            result = 0.5f;

        return result;
    }

    //Funzione di check se ha colpito o no
    //Avendo messo il Random con float il valore comprende anche il 99f
    public static bool HasHit(Stats attacker, Stats defender)
    {
        int hitChance = attacker.aim - defender.eva;
        float hitValue = Random.Range(0f, 99f);
        if (hitValue > hitChance)
        {
            Debug.Log("MISS");
            return false;
        }
        return true;
    }

    //Verifica se è un Critico o no
    public static bool IsCrit(int critValue)
    {
        float critHit = Random.Range(0f, 99f);
        if (critHit > critValue)
        {
            Debug.Log("CRIT");
            return true;
        }
        return false;
    }
    //Calcolo del danno
    public static int CalculateDamage(Hero attacker, Hero defender)
    {
        Stats attackTotal = Stats.Sum(attacker.GetBaseStats(), attacker.GetWeapon().GetStats());//Attaccante Stats basi di Hero + Stats di Weapon
        Stats defensTotal = Stats.Sum(defender.GetBaseStats(), defender.GetWeapon().GetStats());//Difensore Stats basi di Hero + Stats di Weapon

        int selectedDefence;     //variabile per calcolare poi la difesa da usare e mantenerla fuori dall'if 
        int baseDamage;         // danno base attaccante senza elementi

        //Variabile dei danni BASE se magici o fisici
        if (attacker.GetWeapon().GetDmgType() == Weapon.DAMAGE_TYPE.PHYSICAL)
        {
            selectedDefence = defensTotal.def;
            baseDamage = attackTotal.atk - selectedDefence;

        }
        else if (attacker.GetWeapon().GetDmgType() == Weapon.DAMAGE_TYPE.MAGICAL)
        {
            selectedDefence = defensTotal.res;
            baseDamage = attackTotal.atk - selectedDefence;
        }
        else
        {
            return 0;
        }

        //Aggiungiamo gli effetti elementali
        ELEMENT attackElement = attacker.GetWeapon().GetElem(); // prende l'elemento d'attacco
        float elementMultiplier = EvaluateElementalModifier(attackElement, defender); //Valuta se l'elemento è un Vantaggio o Svantaggio
        float damageAfterElement = baseDamage * elementMultiplier; //danno finale con l'applicazione dell'elemento

        //Aggiungiamo la possibilità di Critico
        if (IsCrit(attacker.GetBaseStats().crt))
        {
            damageAfterElement *= 2;
        }

        //questo int sarà il risultato del danno dell'attacco mentre il return fa tornare il minimo 0 oppure il massimo finalDamage
        int finalDamage = Mathf.FloorToInt(damageAfterElement);
        return Mathf.Max(0,finalDamage);

    }
}
