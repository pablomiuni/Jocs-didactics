using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Nivell", menuName = "Scriptable Objects/Nivell")]
    public class NivellSO : ScriptableObject
    {
        [Header("Diálogos del Nivel")]
        [SerializeField] private ConversacionSO conversacioInicial;
        [SerializeField] private ConversacionSO conversacioFinal;

        public ConversacionSO ConversacioInicial => conversacioInicial;
        public ConversacionSO ConversacioFinal => conversacioFinal;

        //se pot posar ací les condicions de plat específiques de cada animal
        //se pot fer referència als scripts q ja tens dels plats
    }
}
