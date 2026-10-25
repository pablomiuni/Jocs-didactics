using UnityEngine;

namespace SistemaDialogo
{
    [System.Serializable]
    public class DialogoTurno
    {
        [field: SerializeField]
        public DialogoPersonaje Personatge { get; private set; }

        [SerializeField, TextArea(2, 4)]
        private string liniaDialeg = string.Empty;

        public string LiniaDialeg => liniaDialeg;
    }
}
