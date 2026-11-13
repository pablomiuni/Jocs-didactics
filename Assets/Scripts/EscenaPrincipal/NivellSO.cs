using UnityEngine;
using System;
using System.Linq;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Nivell", menuName = "Scriptable Objects/Nivell")]
    public class NivellSO : ScriptableObject
    {
        [Header("Diàlegs del nivell")]
        [SerializeField] private ConversacionSO demanda;
        [SerializeField] private ConversacionSO valoracioN;
        [SerializeField] private ConversacionSO valoracioP;
        [SerializeField] private DialogoPersonaje client;
        [SerializeField] private PlatSO plat;

        public ConversacionSO convDemanda => demanda;
        public ConversacionSO convValoracioNegativa => valoracioN;
        public ConversacionSO convValoracioPositiva => valoracioP;
        public DialogoPersonaje clientNivell => client;
        public PlatSO platDemanat => plat;

        /*
        public int ComprobarPlat(int mode, PlatSO p)
        {
            int estrelles = 0;

            if (mode == 0) // EXACTE: tots els ingredients tenen que ser iguals
            {
                string[] ingredientsDemanats = platDemanat.Ingredients;
                string[] ingredientsActuals = p.Ingredients;

                for(int i = 0;i < ingredientsDemanats.Length;i++)
                    if (ingredientsActuals.Contains(ingredientsDemanats[i]))
                        estrelles++;
            }

            return estrelles;
        }
        */
        //se pot posar ací les condicions de plat específiques de cada animal
        //se pot fer referència als scripts q ja tens dels plats
    }
}
