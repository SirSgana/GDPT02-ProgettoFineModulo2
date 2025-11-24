using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class M1ProjectTest : MonoBehaviour
{
    [SerializeField] Hero a;
    [SerializeField] Hero b;

    //Creiamo un attacker e defender per prendere le stats solo una volta e non duplicare la logica
    Hero attacker;
    Hero defender;
    bool firstTurnSet = false; //questa bool ci consente di fare una sola volta il check di chi attacca e non impallare nulla in update

    // Update is called once per frame
    void Update()
    {
        if (!a.IsAlive() || !b.IsAlive()) { return; }// il ! è negato quindi se a o b ha meno di 0 hp return. 

        if (firstTurnSet == false)
        {
            PrimoAttacco();
            firstTurnSet = true;
        }

        SequenzaAttacco();
    }
    void PrimoAttacco()
    {
        if (a.GetBaseStats().spd > b.GetBaseStats().spd)
        {
            attacker = a;
            defender = b;
            Debug.Log("A attacca e B si difende");
        }
        else
        {
            attacker = b;
            defender = a;
            Debug.Log("B attacca ed A si difende");
        }
    }

    void SequenzaAttacco()
    {
       //prendiamo le stats e la variabile se colpisce (hasHit) 
        Stats attackerTotal = Stats.Sum(attacker.GetBaseStats(), attacker.GetWeapon().GetStats());
        Stats defenderTotal = Stats.Sum(defender.GetBaseStats(), defender.GetWeapon().GetStats());
        bool hasHit = GameFormulas.HasHit(attackerTotal, defenderTotal);

        //assegnamo un if nel caso colpisce va avanti nel caso di miss la logica ricomincia
        if (hasHit) { Debug.Log("HIT");}
        else
        {
            Debug.Log("MISS"); //richiesta dal compito
            Hero cambio = attacker;
            attacker = defender;
            defender = cambio;
            Debug.Log("CAMBIO TURNO!!!!");
            //qui ho implementato anche la logica del cambio turno perchè se no non aveva senso che Hero potesse missare sempre
        }

        //Creiamo un atk da confrontare con la weakness e la resistance
        ELEMENT atkElem = attacker.GetWeapon().GetElem();
        ELEMENT weak = defender.GetWeakness();
        ELEMENT resist = defender.GetResistance();

        //Assegnamo un if per valutare se il colpo è in vantaggio o svantaggio oppure nessuno dei due
        if (atkElem == weak) { Debug.Log("WEAKNESS"); }
        else if (atkElem == resist) { Debug.Log("RESIST"); }
        else { Debug.Log("Normal Attack"); }

        //chiamiamo il calcolo del danno e ne creiamo un intero stampando il risultato
        int damage = GameFormulas.CalculateDamage(attacker, defender);
        Debug.Log("Danno inflitto: " + damage);

        //danni subiti dal difensore ed Hp rimasti
        defender.TakeDamage(damage);
        Debug.Log("HP rimanenti di" + defender.GetName() + ": " + defender.GetHp());

        if (defender.IsAlive() == false)
        {
            Debug.Log(attacker.GetName() + "Ha vinto");
            return;
        }

        Hero temp = attacker;
        attacker = defender;
        defender = temp;

        Debug.Log("CAMBIO TURNO!!!!");
    }
}
