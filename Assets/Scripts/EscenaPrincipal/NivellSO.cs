using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Nivell", menuName = "Scriptable Objects/Nivell")]
    public class NivellSO : ScriptableObject
    {
        [Header("Diálogos del Nivel")]
        [SerializeField] private ConversacionSO demanda;
        [SerializeField] private ConversacionSO valoracio;
        [SerializeField] private DialogoPersonaje client;

        public ConversacionSO convDemanda => demanda;
        public ConversacionSO convValoracio => valoracio;
        public DialogoPersonaje clientNivell => client;

        //se pot posar ací les condicions de plat específiques de cada animal
        //se pot fer referència als scripts q ja tens dels plats
    }
}
