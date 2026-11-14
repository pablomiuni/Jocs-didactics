using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace UnDiaAlBosc
{
    public class RecipeBookManager : MonoBehaviour
    {
        [Header("Manager d'animacions")]
        [SerializeField] private AnimationManager animationManager;

        [Header("Info Receptes")]
        [SerializeField] public List<PlatSO> receptesObtingudes = new List<PlatSO>();

        [Header("Canvas Pàgina Esquerra")]
        [SerializeField] private Transform contenidorPlats; // El objeto con el Grid Layout Group
        [SerializeField] private GameObject botoPlatPrefab; // El prefab de 1 botón de plato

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

        public void DesbloquejarPlat(PlatSO platNou)
        {
            if (platNou.Desbloquejat) return;

            platNou.Desbloquejat = true;
            receptesObtingudes.Add(platNou);
            
            CrearBotoEnReceptari(platNou);
        }

        private void CrearBotoEnReceptari(PlatSO plat)
        {
            // 1. Creamos el objeto padre (el fondo oscuro) dentro del Grid Layout Group
            GameObject nouBoto = Instantiate(botoPlatPrefab, contenidorPlats);

            // 2. Buscamos el componente Button en el hijo
            Button botoFill = nouBoto.GetComponentInChildren<Button>();

            // 3. Cambiamos el sprite de la imagen que está en ese mismo hijo
            botoFill.GetComponent<Image>().sprite = plat.Imatge;

            // 4. Le asignamos el evento onClick al botón del hijo
            botoFill.onClick.AddListener(() => MostrarPlat(plat));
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
