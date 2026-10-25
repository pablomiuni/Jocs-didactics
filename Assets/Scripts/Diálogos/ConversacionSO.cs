using System.Collections.Generic;
using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "New Conversació", menuName = "Scriptable Objects/Conversació")]
    public class ConversacionSO : ScriptableObject
    {
        [SerializeField] private List<DialogoTurno> tornDialegLlista;

        public List<DialogoTurno> TornDialegLlista => tornDialegLlista;
    }
}
