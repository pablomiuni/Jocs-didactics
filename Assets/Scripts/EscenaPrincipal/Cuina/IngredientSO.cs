using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Ingredient", menuName = "Scriptable Objects/Ingredient")]
    public class IngredientSO : ScriptableObject
    {
        [Header("Paràmetres Ingredient")]
        [SerializeField] private bool desbloquejatPerDefecte;
        [SerializeField] private Sprite imatge;
        [SerializeField] private string descripcio;
        [SerializeField] private int grupAlimentari; // 0 proteicc, 1 carbohidrats, 2 verdures i fruites

        [System.NonSerialized] private bool desbloquejatActual;

        public bool Desbloquejat 
        { 
            get => desbloquejatActual; 
            set => desbloquejatActual = value; 
        }
        public Sprite Imatge => imatge;
        public string Descripcio => descripcio;
        public int GrupAlimentari => grupAlimentari;

        private void OnEnable()
        {
            desbloquejatActual = desbloquejatPerDefecte;
        }
    }
}
