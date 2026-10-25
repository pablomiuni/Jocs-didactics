using UnityEngine;

namespace SistemaDialogo
{
    public class GameManager:MonoBehaviour
    {
        [SerializeField] private GameObject canvaDialog;
        [SerializeField] private GameObject canvaMostrador;
        [SerializeField] private GameObject canvaTaulell;
        [SerializeField] private LevelManager levelManager;

        [SerializeField] private string[] nomsFondos;

        public void canviarMostradorTaulell(string s) {
            string pantallaActual = s.ToLower();
            
            if (pantallaActual == "mostrador"){
                canvaMostrador.SetActive(false);
                canvaTaulell.SetActive(true);
            } else if (pantallaActual == "taulell"){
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
        }
    }
}
