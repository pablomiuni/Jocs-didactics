using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "New Dialogo Personaje", menuName = "Scriptable Objects/Dialogo Personaje")]
    public class DialogoPersonaje : ScriptableObject
    {
        [Header("Información del Personaje")]
        [SerializeField] private string nomPersonatge;
        [SerializeField] private Sprite imatgePersonatge;

        public string NomP => nomPersonatge;
        public Sprite ImatgeP => imatgePersonatge;
    }
}
