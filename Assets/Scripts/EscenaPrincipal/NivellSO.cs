using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Nivell", menuName = "Scriptable Objects/Nivell")]
    public class NivellSO : ScriptableObject
    {
        [Header("Di�logos del Nivel")]
        [SerializeField] private ConversacionSO demanda;
        [SerializeField] private ConversacionSO valoracioN;
        [SerializeField] private ConversacionSO valoracioP;
        [SerializeField] private DialogoPersonaje client;
        [SerializeField] private string[] plat;

        public ConversacionSO convDemanda => demanda;
        public ConversacionSO convValoracioNegativa => valoracioN;
        public ConversacionSO convValoracioPositiva => valoracioP;
        public DialogoPersonaje clientNivell => client;
        public string[] platDemanat => plat;

        //se pot posar ac� les condicions de plat espec�fiques de cada animal
        //se pot fer refer�ncia als scripts q ja tens dels plats
    }
}
