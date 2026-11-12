using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace UnDiaAlBosc
{
    public class RecipeBookManager : MonoBehaviour
    {
        [System.Serializable]
        public struct PlatUI
        {
            public PlatSO plat;           // El ScriptableObject (la clave)
            public GameObject botoPlat;   // El botón o ficha en el Canvas (el valor)
        }

        [Header("Canvas Pàgina Esquerra")]
        public List<PlatUI> llistaPlatsUI; // Aquí arrastras tus pares en el Inspector

        // 2. Este es el diccionario real que usaremos por código (es ultra rápido)
        private Dictionary<PlatSO, GameObject> diccionariPlats = new Dictionary<PlatSO, GameObject>();

        [Header("Canvas Info Plat")]
        [SerializeField] private GameObject canvaPagPlat;
        [SerializeField] private Image imatgePlat;
        [SerializeField] private TextMeshProUGUI descripcioPlat;
        [SerializeField] private Image[] ingredientsPlat;

        [Header("Canvas Info Ingredient")]
        [SerializeField] private GameObject canvaPagIngredient;
        [SerializeField] private Image imatgeIngredient;
        [SerializeField] private TextMeshProUGUI descripcioIngredient;

        private PlatSO platActual;

        private void Awake()
        {
            // Al arrancar, volcamos la lista del Inspector al Diccionario
            foreach (PlatUI element in llistaPlatsUI)
            {
                if (element.plat != null && element.botoPlat != null)
                {
                    diccionariPlats[element.plat] = element.botoPlat;
                    
                    // Aprovechamos para dejarlo activado o desactivado según su estado inicial
                    element.botoPlat.SetActive(element.plat.Desbloquejat);
                }
            }
        }

        public void desbloquejarPlat(PlatSO platNou)
        {
            platNou.Desbloquejat = true;
            diccionariPlats[platNou].SetActive(platNou.Desbloquejat);
        }

        public void MostrarPlat(PlatSO plat)
        {
            platActual = plat;

            imatgePlat.sprite = plat.Imatge;
            descripcioPlat.text = plat.Descripcio;

            if (ingredientsPlat.Length == plat.Ingredients.Length)
            {
                for (int i = 0; i < ingredientsPlat.Length; i++)
                {
                    ingredientsPlat[i].sprite = plat.Ingredients[i].Imatge;
                }
            }

            canvaPagPlat.SetActive(true);
            canvaPagIngredient.SetActive(false);
        }

        public void MostrarIngredients(int numIngredient)
        {
            if (platActual != null)
            {
                imatgeIngredient.sprite = platActual.Ingredients[numIngredient].Imatge;
                descripcioIngredient.text = platActual.Ingredients[numIngredient].Descripcio;
            }

            canvaPagPlat.SetActive(false);
            canvaPagIngredient.SetActive(true);
        }
    }
}
