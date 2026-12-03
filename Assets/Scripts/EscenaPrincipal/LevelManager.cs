using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;


namespace UnDiaAlBosc
{
    public class LevelManager : MonoBehaviour
    {
        [Header("Llista fons i propietats")]
        [SerializeField] private List<Sprite> llistaFons;
        [SerializeField] private Image fonsSprite;
        [SerializeField] private RectTransform fonsTamany;

        [Header("Llista de nivells")]
        [SerializeField] private List<NivellSO> llistaNivells;

        [Header("Ramon i Marta")]
        [SerializeField] private Sprite ramonImatge;
        [SerializeField] private Sprite martaImatge;

        [Header("RecuadreMarta")]
        [SerializeField] private GameObject recuadreMarta;
        [SerializeField] private TextMeshProUGUI descripcioIngredientMarta;

        [Header("Configuració canvi de temps")]
        [SerializeField] private ConversacionSO conversaCanviNit;
        [SerializeField] private int nivellCanviTarde;
        [SerializeField] private int nivellCanviNit;
        [SerializeField] private Color colorDia = Color.white;
        [SerializeField] private Color colorTarde = Color.orange;
        [SerializeField] private Color colorNit = Color.blue;

        [Header("Managers")]
        [SerializeField] private AnimationManager animationManager;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private DishManager dishManager;
        [SerializeField] private DialegManager dialegManager;
        [SerializeField] private RecipeBookManager receptesManager;
        [SerializeField] private TutorialManager tutorialManager;

        [Header("Botons de canvi de pantalla")]
        [SerializeField] private Button botoCanviPantalla;
        [SerializeField] private Button botoEmplatar;

        [Header("Paràmetres per desbloquetjar ingredients")]
        [SerializeField] private Transform contenidorIngredientsProteics;
        [SerializeField] private Transform contenidorIngredientsCarbohirats;
        [SerializeField] private Transform contenidorIngredientsFV;
        [SerializeField] private GameObject ingredientPrefab; // El prefab de 1 botón de plato

        [Header("Imatge Client (per assegurar)")]
        [SerializeField] private Image imatgeClient;

        [Header("No tocar aquest paràmetre")]
        public bool mostrarNovaRecepta;

        private NivellSO nivellActual;
        private int indexNivellActual;

        //Subscripció a events
        private void OnEnable()
        {
            // Subscripció a l'esdeveniment d'entregar plat
            if (dishManager != null)
            {
                dishManager.OnPlatEntregat += IniciarDiàlegValoració;
            }
        }

        private void OnDisable()
        {
            // Desubscripció per a evitar errors de memòria
            if (dishManager != null) 
            {
                dishManager.OnPlatEntregat -= IniciarDiàlegValoració;
            }
        }
        void Start()
        {
            if (fonsSprite == null || fonsTamany == null)
            {
                Debug.LogError("L'Image del fons o el RectTransform no estan assignats al LevelManager.");
                return;
            }
            fonsTamany.sizeDelta = new Vector2(1920f, 1080f);
            //Vector2(Screen.width, Screen.height) per a adaptar-la a qualsevol resolució de pantalla
            //crec q lo de la resolució de la pantalla se pot fer desde el propi canvas en Unity
            mostrarNovaRecepta = false;
        }

        public void canviarFons(int i)
        {
            if (llistaFons != null && i >= 0 && i < llistaFons.Count)
            {
                fonsSprite.sprite = llistaFons[i];
            }
            else
            {
                Debug.LogWarning("No hi ha més fons a la llista.");
            }
        }

        //Tutorial
        public void Tutorial()
        {
            indexNivellActual = 0;
            nivellActual = llistaNivells[indexNivellActual];

            if (botoCanviPantalla != null)
            {
                botoCanviPantalla.gameObject.SetActive(false);
            }

            dialegManager.IniciarDialeg(nivellActual.convDemanda, PrimerPlat);

        }

        public void PrimerPlat()
        {
            if (botoCanviPantalla != null)
            {
                botoCanviPantalla.gameObject.SetActive(true);
            }
            dishManager.nivellActual = nivellActual;

            tutorialManager.ActivarPanelMostrador(true);
        }

        public void TutorialFinalitzat()
        {
            nouNivell(1);
        }

        //Gestó nivells
        public void nouNivell(int i)
        {
            if (indexNivellActual >= llistaNivells.Count)
            {
                indexNivellActual = 0;
                i = 0;
                CanviarColorFons(colorDia);
            }

            if (llistaNivells != null && i >= 0 && i < llistaNivells.Count)
            {
                nivellActual = llistaNivells[i];
                indexNivellActual = i;

                if (indexNivellActual == nivellCanviTarde)
                {
                    CanviarColorFons(colorTarde);
                    FerCanviNivell();
                }
                else if (indexNivellActual == nivellCanviNit)
                {
                    CanviarColorFons(colorNit);
                    dialegManager.ColocarPersonatges(martaImatge);
                    dialegManager.IniciarDialeg(conversaCanviNit, FerCanviNivell);
                } else {
                    FerCanviNivell();
                }
            }
            else Debug.LogWarning("No hi ha més nivells a la llista.");
        }

        private void FerCanviNivell()
        {
            if (nivellActual.clientNivell != null) 
            {
                animationManager.ConfigurarClient(nivellActual.clientNivell.ImatgeP);
            }

            if (botoCanviPantalla != null)
            {
                botoCanviPantalla.gameObject.SetActive(false);
            }

            animationManager.vindreClient(() =>
            {
                dialegManager.IniciarDialeg(nivellActual.convDemanda, OnDemandaFinalitzada);
            });

            dishManager.nivellActual = nivellActual;
        }

        private void CanviarColorFons(Color c)
        {
            fonsSprite.color = c;
        }

        public void OnDemandaFinalitzada()
        {
            imatgeClient.sprite = nivellActual.clientNivell.ImatgeP;

            if (nivellActual.ingredientsObtesosPreEntrega.Length > 0)
            {
                StartCoroutine(ObtindreIngredients(true));
            }

            if (!nivellActual.platDemanat.Desbloquejat)
            {
                receptesManager.DesbloquejarPlat(nivellActual.platDemanat);
                mostrarNovaRecepta = true;
            }
        }

        public void AnimacioDesbloquetjarRecepta()
        {
            mostrarNovaRecepta = false;
            animationManager.IniciarAnimacioDesbloqueig(nivellActual.platDemanat.Imatge);
        }

        private void IniciarDiàlegValoració()
        {
            // 1. Canviem la pantalla al mostrador mitjançant el GameManager
            if (gameManager != null)
            {
                gameManager.canviarMostradorTaulell("mostrador");
            }

            if (botoCanviPantalla != null)
            {
                botoCanviPantalla.gameObject.SetActive(false);
            }

            if(indexNivellActual == 0)
            {
                dialegManager.IniciarDialeg(nivellActual.convValoracioPositiva, TutorialFinalitzat);
                return;
            }

            ConversacionSO valoracio;
            if (dishManager.estrelles > 1){
                valoracio = nivellActual.convValoracioPositiva;

                // 2. Iniciem el segon diàleg de valoració
                // Passa de nivell
                if (nivellActual != null && valoracio != null)
                {
                    PasarNivellFinalitzada();
                }
            }
            else
            {
                valoracio = nivellActual.convValoracioNegativa;
                dialegManager.IniciarDialeg(valoracio, RepetirNivell);
            }
        }

        private void PasarNivellFinalitzada()
        {
            StartCoroutine(FaseValoracioIDialegSequence());
        }

        private IEnumerator FaseValoracioIDialegSequence()
        {
            yield return new WaitForSeconds(0.7f);
            // 1r la valoració
            yield return StartCoroutine(AnimacioValoracio());


            dialegManager.IniciarDialeg(nivellActual.convValoracioPositiva, () => 
            {
                StartCoroutine(FasePostDialegSequence());
            });
        }

        private IEnumerator FasePostDialegSequence()
        {
            yield return StartCoroutine(ObtindreIngredients(false));
            dialegManager.AsegurarMarxaClient(ramonImatge, nivellActual.clientNivell.ImatgeP);
            animationManager.marxarClient();
            yield return new WaitForSeconds(5f);
            animationManager.FlipImatgeClient();
            indexNivellActual++;
            nouNivell(indexNivellActual);
        }

        private void RepetirNivell()
        {
            StartCoroutine(AnimacioValoracio());
            botoCanviPantalla.gameObject.SetActive(true);
        }

        private IEnumerator AnimacioValoracio()
        {
            int estrellesAconseguides = dishManager.estrelles;

            // 2. Executem l'animació de les estrelles i ESPEREM que acabi
            yield return StartCoroutine(animationManager.AnimacioEstrellesCoroutine(estrellesAconseguides));

            // 3. Petit temps d'espera opcional després que desapareguin les estrelles
            yield return new WaitForSeconds(0.5f);
        }

        private IEnumerator ObtindreIngredients(bool preEntrega)
        {
            if (preEntrega)
            {
                foreach (IngredientSO i in nivellActual.ingredientsObtesosPreEntrega)
                {
                    receptesManager.DesbloquetjarIngredient(i);
                    yield return StartCoroutine(DesbloquetjarIngredient(i));
                    yield return StartCoroutine(MostrarRecuadreMarta(i));
                }

                botoCanviPantalla.gameObject.SetActive(true);
            } else {
                foreach (IngredientSO i in nivellActual.ingredientsObtesosPostEntrega)
                {
                    receptesManager.DesbloquetjarIngredient(i);
                    yield return StartCoroutine(DesbloquetjarIngredient(i));
                    yield return StartCoroutine(MostrarRecuadreMarta(i));
                }
            }
            
            yield return null;
        }

        private IEnumerator MostrarRecuadreMarta(IngredientSO i)
        {
            recuadreMarta.SetActive(true);
            descripcioIngredientMarta.text = i.Descripcio;

            // Espera un frame para evitar que un clic previo cierre el recuadro al instante
            yield return null;

            yield return new WaitUntil(() =>
                Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)
            );

            recuadreMarta.SetActive(false);
        }

        private IEnumerator DesbloquetjarIngredient(IngredientSO nouIngredient)
        {
            if (nouIngredient.Desbloquejat) yield break;

            nouIngredient.Desbloquejat = true;

            CrearIngredientEnTaulell(nouIngredient);

            yield return animationManager.IniciarAnimacioIngredient(nouIngredient.Imatge);
        }

        private void CrearIngredientEnTaulell(IngredientSO nIngredient)
        {
            // 1. Creamos el objeto padre (el fondo oscuro) dentro del Grid Layout Group
            Transform contenidorDesti = ObtenirContenidorPerGrup(nIngredient.GrupAlimentari);
            GameObject nouIngredientGO = Instantiate(ingredientPrefab, contenidorDesti);

            nouIngredientGO.GetComponent<Image>().sprite = nIngredient.Imatge;
            nouIngredientGO.GetComponent<IngredientController>().platManager = dishManager;
            nouIngredientGO.GetComponent<IngredientController>().ingredient = nIngredient;
            nouIngredientGO.GetComponent<IngredientController>().distanciaDeteccioSlot = 1.1f;
        }

        private Transform ObtenirContenidorPerGrup(int grupAlimentari)
        {
            switch (grupAlimentari)
            {
                case 0: return contenidorIngredientsProteics;
                case 1: return contenidorIngredientsCarbohirats;
                case 2: return contenidorIngredientsFV;
                default: return contenidorIngredientsProteics;
            }
        }
    }
}
