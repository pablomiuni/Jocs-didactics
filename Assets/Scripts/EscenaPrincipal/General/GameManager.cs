using UnityEngine;

namespace UnDiaAlBosc
{
    public class GameManager:MonoBehaviour
    {
        [Header("Canvas")]
        [SerializeField] private GameObject canvaDialog;
        [SerializeField] private GameObject canvaMostrador;
        [SerializeField] private GameObject canvaTaulell;

        [Header("Managers")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private AnimationManager animationManager;

        [Header("Llista nom fondos")]
        [SerializeField] private string[] nomsFondos;

        [Header("Animació del Client")]
        [SerializeField] private RectTransform clientRectTransform;
        [SerializeField] private Vector2 posIniciClient = new Vector2(-1000f, 0f); // Fora de pantalla (esquerra)
        [SerializeField] private Vector2 posFinalClient = new Vector2(0f, 0f);     // Davant del mostrador
        [SerializeField] private float duracioAnimacio = 2f;
        [SerializeField] private float alturiaSalt = 40f;
        [SerializeField] private int numeroSalts = 3;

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

                if (levelManager != null)
                {
                    levelManager.canviarFons(nomsFondos[1]);
                }
            }

            if (Input.GetKeyDown(KeyCode.M))
            {
                if (canvaMostrador.activeSelf){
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
    }
}
