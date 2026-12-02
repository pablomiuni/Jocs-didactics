using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Necesario para controlar el componente Image

namespace UnDiaAlBosc
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private string nomDeLEscena;

        [Header("Configuració del Fons")]
        [SerializeField] private Image fons;
        [SerializeField] private float duracioPerFase = 8f;

        [Header("Colors del Cicle")]
        [SerializeField] private Color colorDia = Color.white;
        [SerializeField] private Color colorTarde = new Color(1f, 0.55f, 0.2f);
        [SerializeField] private Color colorNit = new Color(0.1f, 0.15f, 0.4f);
        [SerializeField] private Color colorAlba = new Color(1f, 0.65f, 0.75f);

        private void Start()
        {
            // Comencem el cicle infinit en carregar l'escena
            if (fons != null)
            {
                StartCoroutine(CicleDiaNit());
            }
        }

        public void començarJoc()
        {
            SceneManager.LoadScene(nomDeLEscena);
        }

        public void eixirDelJoc()
        {
            Debug.Log("S'ha tancat el joc."); // Es mostra al directori de proves de Unity
            Application.Quit();
        }

        private IEnumerator CicleDiaNit()
        {
            // Guardem els colors en una llista ordenada
            Color[] fases = { colorDia, colorTarde, colorNit, colorAlba };
            int indexActual = 0;

            // Ens assegurem que comence amb el color de dia
            fons.color = fases[0];

            // Bucle infinit mentre l'escena estiga activa
            while (true)
            {
                // Calculem quin és el següent color (i si arriba al final, torna al 0)
                int seguentIndex = (indexActual + 1) % fases.Length;

                Color colorInicial = fases[indexActual];
                Color colorObjectiu = fases[seguentIndex];
                float tempsTranscorregut = 0f;

                // Transició suau entre el color actual i el següent
                while (tempsTranscorregut < duracioPerFase)
                {
                    tempsTranscorregut += Time.deltaTime;
                    float percentatge = tempsTranscorregut / duracioPerFase;
                    
                    fons.color = Color.Lerp(colorInicial, colorObjectiu, percentatge);
                    
                    yield return null; // Espera al següent fotograma
                }

                // Assegurem que el color final siga exacte i passem a la següent fase
                fons.color = colorObjectiu;
                indexActual = seguentIndex;
            }
        }
    }
}