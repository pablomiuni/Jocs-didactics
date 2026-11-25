using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace UnDiaAlBosc
{
    public class RecipeBookManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private AnimationManager animationManager;

        [Header("Canvas Core")]
        [SerializeField] private GameObject pagEsquerraPpal;
        [SerializeField] private GameObject pagDretaPpal;
        [SerializeField] private GameObject pagEsquerraDetall;
        [SerializeField] private GameObject pagDretaDetall;

        [Header("Configuració Prefab Plats")]
        [SerializeField] private Transform contenidorPlatsPpal; // El objeto con el Grid Layout Group
        [SerializeField] private Transform contenidorPlatsDetall; // El objeto con el Grid Layout Group
        [SerializeField] private GameObject botoPlatPrefab; // El prefab de 1 botón de plato

        [Header("Configuració Prefab Ingredients")]
        [SerializeField] private Transform contenidorIngredientsPpal;
        [SerializeField] private Transform contenidorIngredientsDetall;
        [SerializeField] private GameObject botoIngredientPrefab;

        [Header("Canvas Detall")]
        [SerializeField] private TextMeshProUGUI titolSegonaPag;
        [SerializeField] private Image imatge;
        [SerializeField] private TextMeshProUGUI nom;
        [SerializeField] private TextMeshProUGUI descripcio;
        
        [Header("Colors per Grup Alimentari")]
        [SerializeField] private Color colorProteics = Color.red;    // Rojo por defecto
        [SerializeField] private Color colorCarbohidrats = Color.yellow; // Amarillo por defecto
        [SerializeField] private Color colorFruitesVerdures = Color.green;  // Verde por defecto

        private bool enVistaDetallada;

        void Start()
        {
            enVistaDetallada = false;
        }

        public void DesbloquejarPlat(PlatSO platNou)
        {
            if (platNou.Desbloquejat) return;

            platNou.Desbloquejat = true;
            
            CrearBotoPlatEnReceptari(platNou, contenidorPlatsPpal);
        }

        private void CrearBotoPlatEnReceptari(PlatSO plat, Transform contenidor)
        {
            // 1. Creamos el objeto padre (el fondo oscuro) dentro del Grid Layout Group
            GameObject nouBoto = Instantiate(botoPlatPrefab, contenidor);

            // 2. Buscamos el componente Button en el hijo
            Button botoFill = nouBoto.GetComponentInChildren<Button>();

            // 3. Cambiamos el sprite de la imagen que está en ese mismo hijo
            botoFill.GetComponent<Image>().sprite = plat.Imatge;

            // 4. Le asignamos el evento onClick al botón del hijo
            botoFill.onClick.AddListener(() => MostrarPlat(plat));
        }

        public void DesbloquetjarIngredient(IngredientSO ingredientNou)
        {
            if (ingredientNou.Desbloquejat) return;
            
            CrearBotoIngredientEnReceptari(ingredientNou, contenidorIngredientsPpal);
        }

        private void CrearBotoIngredientEnReceptari(IngredientSO ingredient, Transform contenidor)
        {
            // 1. Creamos el objeto padre dentro del Grid Layout Group
            GameObject nouBoto = Instantiate(botoIngredientPrefab, contenidor);

            // 3. PRIMER HIJO (Índice 0): Cambiar el sprite de la imagen
            Transform primerFill = nouBoto.transform.GetChild(0);

            Button botoFill = primerFill.GetComponentInChildren<Button>();
            botoFill.onClick.AddListener(() => MostrarIngredient(ingredient));

            Image imatgeIngredient = primerFill.GetComponent<Image>();
            if (imatgeIngredient != null)
            {
                imatgeIngredient.sprite = ingredient.Imatge;
            }

            // 4. SEGUNDO HIJO (Índice 1): Cambiar el texto y su color
            Transform segonFill = nouBoto.transform.GetChild(1);
            
            // Nota: Si usas el Text legacy de Unity en vez de TextMeshPro, cambia "TextMeshProUGUI" por "Text"
            TextMeshProUGUI textIngredient = segonFill.GetComponent<TextMeshProUGUI>(); 
            
            if (textIngredient != null)
            {
                textIngredient.text = ingredient.Nom;

                // Asignamos el color según el grupo alimentario (ajusta el nombre de la variable del SO)
                switch ((int)ingredient.GrupAlimentari) 
                {
                    case 0:
                        textIngredient.color = colorProteics;
                        break;
                    case 1:
                        textIngredient.color = colorCarbohidrats;
                        break;
                    case 2:
                        textIngredient.color = colorFruitesVerdures;
                        break;
                    default:
                        textIngredient.color = Color.white; // Color de seguridad por si hay otro valor
                        break;
                }
            }
        }

        public void MostrarPlat(PlatSO plat)
        {
            enVistaDetallada = true;

            imatge.sprite = plat.Imatge;
            nom.text = plat.Nom;
            descripcio.text = plat.Descripcio;

            titolSegonaPag.text = "Ingredients";

            NetejarContenidor(contenidorIngredientsDetall);
            foreach(IngredientSO i in plat.Ingredients)
            {
                CrearBotoIngredientEnReceptari(i, contenidorIngredientsDetall);
            }

            CanviarVistaReceptari(enVistaDetallada);
        }

        public void MostrarIngredient(IngredientSO ingredient)
        {
            enVistaDetallada = true;

            imatge.sprite = ingredient.Imatge;
            nom.text = ingredient.Nom;
            descripcio.text = ingredient.Descripcio;

            titolSegonaPag.text = "Receptes";

            NetejarContenidor(contenidorPlatsDetall);
            foreach(PlatSO p in ingredient.PlatsPertanyen)
            {
                if (p.Desbloquejat)
                    CrearBotoPlatEnReceptari(p, contenidorPlatsDetall);
            }

            CanviarVistaReceptari(enVistaDetallada);
        }

        private void NetejarContenidor(Transform contenidor)
        {
            foreach (Transform fill in contenidor)
                Destroy(fill.gameObject);
        }

        public void BotoTornar()
        {
            if (enVistaDetallada)
            {
                enVistaDetallada = false;
                CanviarVistaReceptari(enVistaDetallada);
            }
            else gameManager.activarReceptari(false);
        }

        private void CanviarVistaReceptari(bool anarAVistaDetallada)
        {
            pagEsquerraPpal.SetActive(!anarAVistaDetallada);
            pagDretaPpal.SetActive(!anarAVistaDetallada);
            pagEsquerraDetall.SetActive(anarAVistaDetallada);
            pagDretaDetall.SetActive(anarAVistaDetallada);
        }
    }
}
