using UnityEngine;
using UnityEngine.SceneManagement;


namespace UnDiaAlBosc
{
    public class MainMenuManager : MonoBehaviour
    {
        public string nomDeLEscena;

        public void començarJoc()
        {
            SceneManager.LoadScene(nomDeLEscena);
        }

        public void eixirDelJoc()
        {
            Debug.Log("S'ha tancat el joc."); // Es mostra al directori de proves de Unity
            Application.Quit();
        }
    }
}