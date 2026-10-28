using UnityEngine;

namespace UnDiaAlBosc
{
    public enum FaseJoc
    {
        CiutatDia,
        BoscDia,
        BoscNit,
        CiutatNit
    }

    public class GameManager : MonoBehaviour
    {
        [Header("Canvas")]
        [SerializeField] private GameObject canvaDialog;
        [SerializeField] private GameObject canvaMostrador;
        [SerializeField] private GameObject canvaTaulell;
        [SerializeField] private GameObject canvaConfiguracio;
        [SerializeField] private GameObject canvaReceptari;

        [Header("Managers")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private AnimationManager animationManager;
        [SerializeField] private DialegManager dialegManager;

        [Header("Animació del Client")]
        [SerializeField] private RectTransform clientRectTransform;
        [SerializeField] private Vector2 posIniciClient = new Vector2(-1000f, 0f); // Fora de pantalla (esquerra)
        [SerializeField] private Vector2 posFinalClient = new Vector2(0f, 0f);     // Davant del mostrador
        [SerializeField] private float duracioAnimacio = 2f;
        [SerializeField] private float alturiaSalt = 40f;
        [SerializeField] private int numeroSalts = 3;

        /*
        -----------------------------------------
        FUNCIONS AUXILIARS PER A BOTONS DEL CANVA
        -----------------------------------------
        */


        void Start()
        {
            canvaDialog.SetActive(true);
            canvaMostrador.SetActive(false);
            canvaTaulell.SetActive(false);
            canvaConfiguracio.SetActive(false);
            canvaReceptari.SetActive(false);
            canviarFase(FaseJoc.CiutatDia);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (canvaDialog != null)
                {
                    canvaDialog.SetActive(false);
                }

                if (canvaMostrador != null)
                {
                    canvaMostrador.SetActive(true);
                }
                canviarFase(FaseJoc.BoscDia);
            }

            if (Input.GetKeyDown(KeyCode.M))
            {
                if (canvaMostrador.activeSelf)
                {
                    animationManager.vindreClient(
                            clientRectTransform,
                            posIniciClient,
                            posFinalClient,
                            duracioAnimacio,
                            alturiaSalt,
                            numeroSalts
                        );
                }
            }
        }

        public void canviarMostradorTaulell(string pantallaDesti)
        {
            string desti = pantallaDesti.ToLower();

            if (desti == "taulell")
            {
                canvaMostrador.SetActive(false);
                canvaTaulell.SetActive(true);
            }
            else if (desti == "mostrador")
            {
                canvaTaulell.SetActive(false);
                canvaMostrador.SetActive(true);
            }
        }

        public void activarMenuConfiguracio(bool activar)
        {
            canvaConfiguracio.SetActive(activar);
        }

        public void activarReceptari(bool activar)
        {
            canvaReceptari.SetActive(activar);
        }

        public void canviarFase(FaseJoc novaFase)
        {
            switch (novaFase)
            {
                case FaseJoc.CiutatDia:
                    levelManager.canviarFons(0);
                    //dialegManager.IniciarDialeg();
                    break;
                case FaseJoc.BoscDia:
                    levelManager.canviarFons(1);
                    break;
                case FaseJoc.BoscNit:
                    levelManager.canviarFons(2);
                    break;
                case FaseJoc.CiutatNit:
                    levelManager.canviarFons(3);
                    break;
                default:
                    Debug.LogWarning("Fase de joc desconeguda: " + novaFase);
                    break;
            }

        }
    }
}
