using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Ingredient", menuName = "Scriptable Objects/Ingredient")]
    public class IngredientSO : ScriptableObject
    {
        [Header("Paràmetres Ingredient")]
        [SerializeField] private bool desbloquejatPerDefecte;
        [SerializeField] private Sprite imatge;
        [SerializeField] private string nom;
        [SerializeField] private string descripcio;
        [SerializeField] private int grupAlimentari; // 0 proteicc, 1 carbohidrats, 2 verdures i fruites
        [SerializeField] private PlatSO[] platsPertanyen;

        [System.NonSerialized] private bool desbloquejatActual;

        public bool Desbloquejat 
        { 
            get => desbloquejatActual; 
            set => desbloquejatActual = value; 
        }
        public Sprite Imatge => imatge;
        public string Nom => nom;
        public string Descripcio => descripcio;
        public int GrupAlimentari => grupAlimentari;
        public PlatSO[] PlatsPertanyen => platsPertanyen;

        private void OnEnable()
        {
            desbloquejatActual = desbloquejatPerDefecte;
        }
    }
}
