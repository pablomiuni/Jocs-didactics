using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

namespace UnDiaAlBosc
{
    public class AnimationManager : MonoBehaviour
    {
        [Header("Animació del Client")]
        [SerializeField] private RectTransform clientRectTransform;
        [SerializeField] private Image clientImage;
        [SerializeField] private Vector2 posIniciClient; // Fora de pantalla (esquerra)
        [SerializeField] private Vector2 posFinalClient;     // Davant del mostrador
        [SerializeField] private float duracioAnimacio;
        [SerializeField] private float alturaSalt;
        [SerializeField] private int numeroSalts;

        [Header("Animació Valoració")]
        [SerializeField] private Image[] estrelles; // Ha de tenir 3 estrelles
        [SerializeField] private float tempsVisiblesEstrelles = 2f;
        [SerializeField] private float intervalAparicio = 0.1f;
        [SerializeField] private float intervalDesaparacio = 0.1f;

        public void ConfigurarClient(Sprite spriteClient)
        {
            if (clientImage != null && spriteClient != null)
            {
                clientImage.sprite = spriteClient;
                clientImage.color = new Color32(255, 255, 255, 255);
                clientRectTransform.sizeDelta = new Vector2(700, 700);
            }
        }

        public void FlipImatgeClient()
        {
            clientImage.color = new Color32(255, 255, 255, 255);
            clientRectTransform.sizeDelta = new Vector2(700, 700);
            Vector3 scale = clientRectTransform.localScale;
            scale.x *= -1f;
            clientRectTransform.localScale = scale;
        }

        public void vindreClient(Action alFinalitzar = null)
        {
            StartCoroutine(MoureAmbSalts(clientRectTransform, posIniciClient, posFinalClient, duracioAnimacio, alturaSalt, numeroSalts, alFinalitzar));
        }

        public void marxarClient(Action alFinalitzar = null)
        {
            FlipImatgeClient();
            Vector2 posInici = posFinalClient + new Vector2(700f, 0f);
            Vector2 posFinal = posIniciClient + new Vector2(700f, 0f);
            StartCoroutine(MoureAmbSalts(clientRectTransform, posInici, posFinal, duracioAnimacio, alturaSalt, numeroSalts, alFinalitzar));
        }

        private IEnumerator MoureAmbSalts(RectTransform imatge, Vector2 inici, Vector2 final, float duracio, float alturiaSalt, int numeroSalts, Action alFinalitzar)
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
            alFinalitzar?.Invoke();
        }

        public IEnumerator AnimacioEstrellesCoroutine(int estrellesAconseguides, Action alFinalitzar = null)
        {
            // Array per guardar les escales originals de cada estrella (ex: 0.4, 0.4, 0.4)
            Vector3[] escalesOriginals = new Vector3[estrelles.Length];

            // 1. Preparació inicial de cada estrella
            for (int i = 0; i < estrelles.Length; i++)
            {
                if (estrelles[i] == null) continue;

                // Guardem l'escala base que té configurada a l'Inspector (ex: Vector3(0.4, 0.4, 0.4))
                escalesOriginals[i] = estrelles[i].transform.localScale;

                // Configurem l'Alpha (1.0f si la té, 0.3f opaca si no la té)
                Color colorEstrella = estrelles[i].color;
                colorEstrella.a = (i < estrellesAconseguides) ? 1f : 0.3f;
                estrelles[i].color = colorEstrella;

                // Iniciar desactivades i amb escala a 0
                estrelles[i].transform.localScale = Vector3.zero;
                estrelles[i].gameObject.SetActive(true);
            }

            // 2. Apareixer (Pop In) una per una de 0 -> (EscalaOriginal * 1.25) -> EscalaOriginal
            for (int i = 0; i < estrelles.Length; i++)
            {
                if (estrelles[i] == null) continue;

                Vector3 escalaFinal = escalesOriginals[i];
                Vector3 escalaPop = escalaFinal * 1.25f;

                yield return StartCoroutine(EscalarEstrella(
                    estrelles[i].transform, 
                    Vector3.zero, 
                    escalaPop, 
                    escalaFinal, 
                    0.15f, 
                    0.1f
                ));
                
                yield return new WaitForSeconds(intervalAparicio); // Interval entre aparicions
            }

            // 3. Temps en què es queden les estrelles en pantalla
            yield return new WaitForSeconds(tempsVisiblesEstrelles);

            // 4. Desapareixer (Pop Out) EscalaOriginal -> (EscalaOriginal * 1.25) -> 0
            for (int i = 0; i < estrelles.Length; i++)
            {
                if (estrelles[i] == null) continue;

                Vector3 escalaInicial = escalesOriginals[i];
                Vector3 escalaPop = escalaInicial * 1.25f;
                int index = i; // Copia local per a la llambda

                StartCoroutine(EscalarDesapareixer(
                    estrelles[index].transform, 
                    escalaInicial, 
                    escalaPop, 
                    Vector3.zero, 
                    0.1f, 
                    0.15f, 
                    () =>
                    {
                        estrelles[index].gameObject.SetActive(false);
                        // Restablim l'escala original per si les tornem a activar més avant
                        estrelles[index].transform.localScale = escalesOriginals[index];
                    }
                ));

                yield return new WaitForSeconds(intervalDesaparacio);
            }

            // Esperem que s'acabi la transició de desaparició
            yield return new WaitForSeconds(0.3f);

            alFinalitzar?.Invoke();
        }

        // Sub-corrutina per a fer l'escala d'Aparició: 0 -> 1.25 -> 1.0
        private IEnumerator EscalarEstrella(Transform target, Vector3 inici, Vector3 pop, Vector3 objectiu, float tempsPop, float tempsNormal)
        {
            float t = 0f;
            // Fase 1: Creixer de 0 a 1.25
            while (t < tempsPop)
            {
                t += Time.deltaTime;
                target.localScale = Vector3.Lerp(inici, pop, t / tempsPop);
                yield return null;
            }

            t = 0f;
            // Fase 2: Tornar de 1.25 a 1.0
            while (t < tempsNormal)
            {
                t += Time.deltaTime;
                target.localScale = Vector3.Lerp(pop, objectiu, t / tempsNormal);
                yield return null;
            }

            target.localScale = objectiu;
        }

        // Sub-corrutina per a fer l'escala de Desaparició: 1.0 -> 1.25 -> 0.0
        private IEnumerator EscalarDesapareixer(Transform target, Vector3 inici, Vector3 pop, Vector3 objectiu, float tempsPop, float tempsDesapareixer, Action alFinal)
        {
            float t = 0f;
            // Fase 1: Creixer un poquet (1.0 a 1.25)
            while (t < tempsPop)
            {
                t += Time.deltaTime;
                target.localScale = Vector3.Lerp(inici, pop, t / tempsPop);
                yield return null;
            }

            t = 0f;
            // Fase 2: Encongir fins a 0
            while (t < tempsDesapareixer)
            {
                t += Time.deltaTime;
                target.localScale = Vector3.Lerp(pop, objectiu, t / tempsDesapareixer);
                yield return null;
            }

            target.localScale = objectiu;
            alFinal?.Invoke();
        }
    }
}
