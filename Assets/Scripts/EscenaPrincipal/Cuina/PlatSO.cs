using UnityEngine;

namespace UnDiaAlBosc
{
    [CreateAssetMenu(fileName = "new Plat", menuName = "Scriptable Objects/Plat")]
    public class PlatSO : ScriptableObject
    {
        [Header("Paràmetres Plat")]
        [SerializeField] private bool desbloquejat;
        [SerializeField] private Sprite imatge;
        [SerializeField] private string descripcio;
        [SerializeField] private IngredientSO[] ingredients;

        public bool Desbloquejat 
        { 
            get => desbloquejat; 
            set => desbloquejat = value; 
        }
        public Sprite Imatge => imatge;
        public string Descripcio => descripcio;
        public IngredientSO[] Ingredients => ingredients;
    }
}
