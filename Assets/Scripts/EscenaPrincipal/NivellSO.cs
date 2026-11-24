using UnityEngine;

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
        [SerializeField] private IngredientSO[] ingredientsObtingutsPreEntrega;
        [SerializeField] private IngredientSO[] ingredientsObtingutsPostEntrega;

        public ConversacionSO convDemanda => demanda;
        public ConversacionSO convValoracioNegativa => valoracioN;
        public ConversacionSO convValoracioPositiva => valoracioP;
        public DialogoPersonaje clientNivell => client;
        public PlatSO platDemanat => plat;
        public IngredientSO[] ingredientsObtesosPreEntrega => ingredientsObtingutsPreEntrega;
        public IngredientSO[] ingredientsObtesosPostEntrega => ingredientsObtingutsPostEntrega;

        
        //se pot posar ací les condicions de plat específiques de cada animal
        //se pot fer referència als scripts q ja tens dels plats
    }
}
