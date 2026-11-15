using UnityEngine;
using UnityEngine.UI;

namespace UnDiaAlBosc
{
    public enum FaseJoc
    {
        CiutatDia,
        Bosc,
        CiutatNit
    }

    public class GameManager : MonoBehaviour
    {
        [Header("Canvas")]
        [SerializeField] private GameObject canvaPersonatges;
        [SerializeField] private GameObject canvaMostrador;
        [SerializeField] private GameObject canvaTaulell;
        [SerializeField] private GameObject canvaConfiguracio;
        [SerializeField] private GameObject canvaReceptari;
        [SerializeField] private Image iconaReceptari;
        [SerializeField] private Sprite spriteReceptari;

        [Header("Managers")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private DialegManager dialegManager;
        [SerializeField] private AnimationManager animationManager;

        [Header("Cinemàtiques")]
        [SerializeField] private ConversacionSO convInicial;
        [SerializeField] private ConversacionSO convFinal;


        [Header("Estat d'animació (per bloquetjar mecàniques)")]
        [SerializeField] public bool animacioEnProces;

        private bool novaReceptaVista;

        /*
        -----------------------------------------
        FUNCIONS AUXILIARS PER A BOTONS DEL CANVA
        -----------------------------------------
        */

        void Start()
        {
            canvaPersonatges.SetActive(true);
            canvaMostrador.SetActive(false);
            canvaTaulell.SetActive(false);
            canvaConfiguracio.SetActive(false);
            canvaReceptari.SetActive(false);
            canviarFase(FaseJoc.CiutatDia);

            novaReceptaVista = true;
            animacioEnProces = false;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (canvaPersonatges != null)
                {
                    canvaPersonatges.SetActive(false);
                }

                if (canvaMostrador != null)
                {
                    canvaMostrador.SetActive(true);
                }
                canviarFase(FaseJoc.Bosc);
            }
        }

        public void canviarMostradorTaulell(string pantallaDesti)
        {
            string desti = pantallaDesti.ToLower();

            if (desti == "taulell")
            {
                canvaMostrador.SetActive(false);
                canvaTaulell.SetActive(true);

                if (levelManager.mostrarNovaRecepta)
                {
                    levelManager.AnimacioDesbloquetjarRecepta();

                    animacioEnProces = true;
                    novaReceptaVista = false;
                }
                // animationManager.CanviarPantalla(desti);
            }
            else if (desti == "mostrador")
            {
                canvaMostrador.SetActive(true);
                canvaTaulell.SetActive(false);
                // animationManager.CanviarPantalla(desti);
            }
        }

        public void activarMenuConfiguracio(bool activar)
        {
            canvaConfiguracio.SetActive(activar);
        }

        public void activarReceptari(bool activar)
        {
            if (animacioEnProces) return;

            if (!novaReceptaVista)
            {
                iconaReceptari.sprite = spriteReceptari;
                novaReceptaVista = true;
            }

            canvaReceptari.SetActive(activar);
        }

        public void canviarFase(FaseJoc novaFase)
        {
            switch (novaFase)
            {
                case FaseJoc.CiutatDia:
                    levelManager.canviarFons(0);
                    dialegManager.IniciarDialeg(convInicial, marxaAlBosc);
                    break;
                case FaseJoc.Bosc:
                    levelManager.canviarFons(1);
                    canvaPersonatges.SetActive(true);
                    dialegManager.IniciarDialeg(convInicial, mostrarMostrador);
                    break;
                case FaseJoc.CiutatNit:
                    levelManager.canviarFons(3);
                    break;
                default:
                    Debug.LogWarning("Fase de joc desconeguda: " + novaFase);
                    break;
            }

        }

        public void marxaAlBosc()
        {
            canvaPersonatges.SetActive(false);
            canviarFase(FaseJoc.Bosc);
        }

        public void mostrarMostrador()
        {
            canvaMostrador.SetActive(true);
            levelManager.nouNivell(0);
        }
    }
}
