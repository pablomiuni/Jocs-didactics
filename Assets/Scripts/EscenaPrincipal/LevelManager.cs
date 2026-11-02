using UnityEngine;
using UnityEngine.UI;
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

        [Header("Managers")]
        [SerializeField] private AnimationManager animationManager;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private DishManager dishManager;
        [SerializeField] private DialegManager dialegManager;

        [Header("Botons de canvi de pantalla")]
        [SerializeField] private Button botoCanviPantalla;
        [SerializeField] private Button botoEmplatar;

        private NivellSO nivellActual;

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

        public void iniciarDia()
        {
            canviarFons(0);
            //iniciar conversa inicial (ciutat)
            //quan s'acabe la conversa, canviar fons a bosc
            //iniciar conversa de bosc entre els amics
            //Mostrar el mostrador
            //1r nivell (tutorial)
        }

        //Gestió de nivells
        public void nouNivell(int i)
        {
            if (llistaNivells != null && i >= 0 && i < llistaNivells.Count)
            {
                nivellActual = llistaNivells[i];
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
            }
            else Debug.LogWarning("No hi ha més nivells a la llista.");
        }

        public void OnDemandaFinalitzada()
        {
            if (botoCanviPantalla != null)
            {
                botoCanviPantalla.gameObject.SetActive(true);
            }
            //Activar botons de canvi de pantalla
            //El dialeg se oculta directament en DialegManager
            //Esperar a que el jugador clique el botó de emplatar o despres de emplatar clicar el de tornar al mostrador
            //Després activar una segona conversa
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

            // 2. Iniciem el segon diàleg de valoració
            if (nivellActual != null && nivellActual.convValoracio != null)
            {
                dialegManager.IniciarDialeg(nivellActual.convValoracio, OnValoracioFinalitzada);
            }
        }

        private void OnValoracioFinalitzada()
        {
            StartCoroutine(EsperarMarxaClient());
        }

        private IEnumerator EsperarMarxaClient()
        {
            animationManager.marxarClient();
            yield return new WaitForSeconds(5f);
            animationManager.FlipImatgeClient();
            nouNivell(0);
            
        }
    }
}
