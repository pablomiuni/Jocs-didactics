using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Ingredient", menuName = "Scriptable Objects/Ingredient")]
    public class IngredientSO : ScriptableObject
    {
        [Header("Paràmetres Ingredient")]
        [SerializeField] private bool desbloquejat;
        [SerializeField] private Sprite imatge;
        [SerializeField] private string descripcio;

        public bool Desbloquejat 
        { 
            get => desbloquejat; 
            set => desbloquejat = value; 
        }
        public Sprite Imatge => imatge;
        public string Descripcio => descripcio;
    }
}
