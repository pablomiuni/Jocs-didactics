using UnityEngine;
using System.Collections;

namespace UnDiaAlBosc
{
    public class AnimationManager : MonoBehaviour
    {
        [Header("Animació del Client")]
        [SerializeField] private RectTransform clientRectTransform;
        [SerializeField] private Vector2 posIniciClient; // Fora de pantalla (esquerra)
        [SerializeField] private Vector2 posFinalClient;     // Davant del mostrador
        [SerializeField] private float duracioAnimacio;
        [SerializeField] private float alturaSalt;
        [SerializeField] private int numeroSalts;

        public void vindreClient()
        {
            StartCoroutine(MoureAmbSalts(clientRectTransform, posIniciClient, posFinalClient, duracioAnimacio, alturaSalt, numeroSalts));
        }

        private IEnumerator MoureAmbSalts(RectTransform imatge, Vector2 inici, Vector2 final, float duracio, float alturiaSalt, int numeroSalts)
        {
            float tempsPasat = 0f;

            while (tempsPasat < duracio)
            {
                tempsPasat += Time.deltaTime;
                
                // t va de 0.0 a 1.0 segons avança el temps
                float t = Mathf.Clamp01(tempsPasat / duracio);

                // 1. Posició base interpolada entre l'inici i el final
                Vector2 posicioBase = Vector2.Lerp(inici, final, t);

                // 2. Calculem l'alçària del salt amb el valor absolut del sinus
                // Multipliquem per Mathf.PI * numeroSalts per assegurar que cada salt comença i acaba a 0
                float offsetY = Mathf.Abs(Mathf.Sin(t * Mathf.PI * numeroSalts)) * alturiaSalt;

                // 3. Apliquem la posició combinada
                imatge.anchoredPosition = new Vector2(posicioBase.x, posicioBase.y + offsetY);

                yield return null; // Espera al següent frame
            }

            imatge.anchoredPosition = final;
        }
    }
}
