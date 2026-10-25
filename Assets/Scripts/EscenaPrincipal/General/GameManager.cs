using UnityEngine;

namespace SistemaDialogo
{
    public class GameManager:MonoBehaviour
    {
        [SerializeField] private GameObject canvaDialog;
        [SerializeField] private GameObject canvaGamePlay;
        [SerializeField] private LevelManager levelManager;

        [SerializeField] private string[] nomsFondos;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (canvaDialog != null)
                {
                    canvaDialog.SetActive(false);
                }

                if (canvaGamePlay != null)
                {
                    canvaGamePlay.SetActive(true);
                }

                if (levelManager != null)
                {
                    levelManager.canviarFons(nomsFondos[1]);
                }
            }
        }
    }
}
