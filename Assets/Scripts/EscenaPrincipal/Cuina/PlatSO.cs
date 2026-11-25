using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Plat", menuName = "Scriptable Objects/Plat")]
    public class PlatSO : ScriptableObject
    {
        [Header("Paràmetres Plat")]
        [SerializeField] private bool desbloquejatPerDefecte;
        [SerializeField] private Sprite imatge;
        [SerializeField] private string nom;
        [SerializeField] private string descripcio;
        [SerializeField] private IngredientSO[] ingredients;

        [System.NonSerialized] private bool desbloquejatActual;

        public bool Desbloquejat 
        { 
            get => desbloquejatActual; 
            set => desbloquejatActual = value; 
        }
        public Sprite Imatge => imatge;
        public string Nom => nom;
        public string Descripcio => descripcio;
        public IngredientSO[] Ingredients => ingredients;

        private void OnEnable()
        {
            desbloquejatActual = desbloquejatPerDefecte;
        }
    }
}
