using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

namespace UnDiaAlBosc
{
    public class AnimationManager : MonoBehaviour
    {
        [Header("Game manager")]
        [SerializeField] private GameManager gameManager;

        [Header("Animació Canvi Mostrador-Taulell")]
        [SerializeField] private RectTransform mostradorRectTransform;
        [SerializeField] private RectTransform taulellRectTransform;
        [SerializeField] private float duracioCanviPantalla = 0.5f; // Duración de la transición en segundos

        [Header("Animació del Client")]
        [SerializeField] private RectTransform clientRectTransform;
        [SerializeField] private Image clientImage;
        [SerializeField] private Vector2 posIniciClient; // Fora de pantalla (esquerra)
        [SerializeField] private Vector2 posFinalClient; // Davant del mostrador
        [SerializeField] private float duracioAnimacio;
        [SerializeField] private float alturaSalt;
        [SerializeField] private int numeroSalts;

        [Header("Animació Valoració")]
        [SerializeField] private Image[] estrelles; // Ha de tenir 3 estrelles
        [SerializeField] private float tempsVisiblesEstrelles = 2f;
        [SerializeField] private float intervalAparicio = 0.1f;
        [SerializeField] private float intervalDesaparacio = 0.1f;

        [Header("Animació Desbloquejar Recepta")]
        [SerializeField] private Image fonsNegreDesbloqueigPlat;       // Imatge 1920x1080 negra
        [SerializeField] private RectTransform imatgePlatAnim;     // Imatge del plat al centre
        [SerializeField] private TextMeshProUGUI textReceptaAnim;  // Text "Recepta Desbloquejada"
        [SerializeField] private RectTransform iconaReceptari;     // Icona del receptari a la UI

        [Space(5)]
        [SerializeField] private Sprite spriteReceptariNormal;
        [SerializeField] private Sprite spriteReceptariNou;        // El mateix però amb interrogant

        [Space(5)]
        [SerializeField] private Vector3 escalaInicialPlat = new Vector3(1.5f, 1.5f, 1f);
        [SerializeField] private float tempsEsperaLectura = 1.5f;
        [SerializeField] private float duradaViatgeIcona = 0.6f;

        [Header("Animació Desbloqueig Ingredient")]
        [SerializeField] private Image fonsNegreDesbloqueigIngredient;
        [SerializeField] private RectTransform imatgeIngredientAnim;
        [SerializeField] private TextMeshProUGUI textIngredientAnim;
        [SerializeField] private Vector3 escalaInicialIngredient = Vector3.one;

        [Space(5)]
        [SerializeField] private float desplatamentAparicioY = 20f;      // Lo poco que sube al aparecer
        [SerializeField] private float duradaAparicioIngredient = 0.4f;
        [SerializeField] private float tempsLecturaIngredient = 1.2f;

        [Space(5)]
        [SerializeField] private float impulsAmuntY = 25f;               // El saltito hacia arriba antes de caer
        [SerializeField] private float escalaImpuls = 1.2f;              // Cuánto crece en el impulso (x1.2)
        [SerializeField] private float duradaImpuls = 0.25f;

        [Space(5)]
        [SerializeField] private float posicioCaigudaFinalY = -700f;     // Posición Y fuera de pantalla por abajo
        [SerializeField] private float escalaFinalCaiguda = 0.3f;        // Qué tan pequeño se hace al caer
        [SerializeField] private float duradaCaiguda = 0.45f;

        /*
        ------------------------------------------------------------------------------------------
        ANIMACIÓ MOSTRADOR-TAULELL
        ------------------------------------------------------------------------------------------
        */

        public void CanviarMostradorTaulell(bool mostrarTaulell, Action alFinalitzar = null)
        {
            if (mostradorRectTransform == null || taulellRectTransform == null)
            {
                Debug.LogWarning("Falten assignar els RectTransform del Mostrador o del Taulell a l'inspector!");
                alFinalitzar?.Invoke();
                return;
            }

            // Definim les posicions inicials i finals segons la lògica demanada:
            Vector2 iniciMostrador, finalMostrador;
            Vector2 iniciTaulell, finalTaulell;

            if (mostrarTaulell)
            {
                // Mostrador puja de 0 a 1080
                iniciMostrador = new Vector2(mostradorRectTransform.anchoredPosition.x, 0f);
                finalMostrador = new Vector2(mostradorRectTransform.anchoredPosition.x, 1080f);

                // Taulell ve de -1080 a 0
                iniciTaulell = new Vector2(taulellRectTransform.anchoredPosition.x, -1080f);
                finalTaulell = new Vector2(taulellRectTransform.anchoredPosition.x, 0f);
            }
            else
            {
                // Mostrador baixa de 1080 a 0
                iniciMostrador = new Vector2(mostradorRectTransform.anchoredPosition.x, 1080f);
                finalMostrador = new Vector2(mostradorRectTransform.anchoredPosition.x, 0f);

                // Taulell passa de 0 a -1080
                iniciTaulell = new Vector2(taulellRectTransform.anchoredPosition.x, 0f);
                finalTaulell = new Vector2(taulellRectTransform.anchoredPosition.x, -1080f);
            }

            StartCoroutine(AnimarCanviPantalles(iniciMostrador, finalMostrador, iniciTaulell, finalTaulell, duracioCanviPantalla, alFinalitzar));
        }

        private IEnumerator AnimarCanviPantalles(Vector2 iniciM, Vector2 finalM, Vector2 iniciT, Vector2 finalT, float duracio, Action alFinalitzar)
        {
            float tempsPasat = 0f;

            while (tempsPasat < duracio)
            {
                tempsPasat += Time.deltaTime;
                float t = Mathf.Clamp01(tempsPasat / duracio);

                // Apliquem una corba suau (SmoothStep) perquè comenci i acabi fluidament
                float tSuau = Mathf.SmoothStep(0f, 1f, t);

                mostradorRectTransform.anchoredPosition = Vector2.Lerp(iniciM, finalM, tSuau);
                taulellRectTransform.anchoredPosition = Vector2.Lerp(iniciT, finalT, tSuau);

                yield return null;
            }

            // Assegurem posicions exactes al final
            mostradorRectTransform.anchoredPosition = finalM;
            taulellRectTransform.anchoredPosition = finalT;

            alFinalitzar?.Invoke();
        }

        /*
        ------------------------------------------------------------------------------------------
        ANIMACIÓ VINDRE CLIENT
        ------------------------------------------------------------------------------------------
        */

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

        /*
        ------------------------------------------------------------------------------------------
        ANIMACIÓ ESTRELLES
        ------------------------------------------------------------------------------------------
        */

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

        /*
        ------------------------------------------------------------------------------------------
        ANIMACIÓ DESBLOQUETJAR NOVA RECEPTA
        ------------------------------------------------------------------------------------------
        */

        public void IniciarAnimacioDesbloqueig(Sprite spritePlat)
        {
            StartCoroutine(AnimacioDesbloquejarRecepta(spritePlat));
        }

        private IEnumerator AnimacioDesbloquejarRecepta(Sprite spritePlat)
        {
            // --- 1. PREPARACIÓ INICIAL ---
            Vector2 posicioCentreInicial = imatgePlatAnim.anchoredPosition; // Guarda la posició central configurada a l'escena
            Vector3 escalaOriginalText = Vector3.one;
            Vector3 escalaOriginalIcona = iconaReceptari.localScale;

            imatgePlatAnim.GetComponent<Image>().sprite = spritePlat;
            imatgePlatAnim.localScale = escalaInicialPlat;
            
            textReceptaAnim.text = "Nova Recepta Desbloquejada";
            textReceptaAnim.maxVisibleCharacters = 0;
            textReceptaAnim.transform.localScale = escalaOriginalText;

            // Fons negre amb alpha 150 (150 / 255 = ~0.588f)
            Color colorFons = fonsNegreDesbloqueigPlat.color;
            colorFons.a = 150f / 255f;
            fonsNegreDesbloqueigPlat.color = colorFons;

            fonsNegreDesbloqueigPlat.gameObject.SetActive(true);
            imatgePlatAnim.gameObject.SetActive(true);
            textReceptaAnim.gameObject.SetActive(true);

            // --- 2. APARICIÓ DEL TEXT POC A POC (Efecte màquina d'escriure) ---
            textReceptaAnim.ForceMeshUpdate();
            int totalCaracters = textReceptaAnim.textInfo.characterCount;
            for (int i = 0; i <= totalCaracters; i++)
            {
                textReceptaAnim.maxVisibleCharacters = i;
                yield return new WaitForSeconds(0.04f); // Velocitat d'aparició de cada lletra
            }

            // --- 3. ESPERA PER LLEGIR ---
            yield return new WaitForSeconds(tempsEsperaLectura);

            // --- 4. DESAPARICIÓ DEL TEXT (Escala a 1.25 i després a 0) ---
            float t = 0f;
            float duradaPop = 0.15f;
            while (t < duradaPop)
            {
                t += Time.deltaTime;
                textReceptaAnim.transform.localScale = Vector3.Lerp(escalaOriginalText, escalaOriginalText * 1.25f, t / duradaPop);
                yield return null;
            }

            t = 0f;
            float duradaAmagar = 0.2f;
            while (t < duradaAmagar)
            {
                t += Time.deltaTime;
                textReceptaAnim.transform.localScale = Vector3.Lerp(escalaOriginalText * 1.25f, Vector3.zero, t / duradaAmagar);
                yield return null;
            }
            textReceptaAnim.gameObject.SetActive(false);

            // --- 5. MOVIMENT DEL PLAT CAP A LA ICONA + REDUCCIÓ + FADE OUT FONS ---
            Vector3 posInicialMon = imatgePlatAnim.position;
            Vector3 posDestiMon = iconaReceptari.position; // Usem .position (World Space) per si tenen diferents pares al Canvas
            float alphaInicialFons = colorFons.a;

            t = 0f;
            while (t < duradaViatgeIcona)
            {
                t += Time.deltaTime;
                float percentatge = t / duradaViatgeIcona;
                // Corba suau (Ease-In-Out) perquè el moviment siga més orgànic
                float corba = percentatge * percentatge * (3f - 2f * percentatge);

                imatgePlatAnim.position = Vector3.Lerp(posInicialMon, posDestiMon, corba);
                imatgePlatAnim.localScale = Vector3.Lerp(escalaInicialPlat, Vector3.zero, corba);

                // El fons negre s'esvaeix mentre el plat viatja
                colorFons.a = Mathf.Lerp(alphaInicialFons, 0f, corba);
                fonsNegreDesbloqueigPlat.color = colorFons;

                yield return null;
            }

            // Amaguem el plat i el fons, i restaurem la posició central per a la pròxima vegada
            imatgePlatAnim.gameObject.SetActive(false);
            fonsNegreDesbloqueigPlat.gameObject.SetActive(false);
            imatgePlatAnim.anchoredPosition = posicioCentreInicial;

            // --- 6. REACCIÓ DE LA ICONA DEL RECEPTARI (Escala x1.35 + Canvi d'sprite) ---
            iconaReceptari.GetComponent<Image>().sprite = spriteReceptariNou;

            t = 0f;
            float duradaBatec = 0.15f;
            while (t < duradaBatec)
            {
                t += Time.deltaTime;
                iconaReceptari.localScale = Vector3.Lerp(escalaOriginalIcona, escalaOriginalIcona * 1.35f, t / duradaBatec);
                yield return null;
            }

            t = 0f;
            while (t < duradaBatec)
            {
                t += Time.deltaTime;
                iconaReceptari.localScale = Vector3.Lerp(escalaOriginalIcona * 1.35f, escalaOriginalIcona, t / duradaBatec);
                yield return null;
            }
            iconaReceptari.localScale = escalaOriginalIcona;

            gameManager.animacioEnProces = false;
        }

        /*
        ------------------------------------------------------------------------------------------
        ANIMACIÓ DESBLOQUETJAR NOU INGREDIENT
        ------------------------------------------------------------------------------------------
        */

        public Coroutine IniciarAnimacioIngredient(Sprite spriteIngredient)
        {
             return StartCoroutine(AnimacioDesbloquejarIngredient(spriteIngredient));
        }

        private IEnumerator AnimacioDesbloquejarIngredient(Sprite spriteIngredient)
        {
            // --- 1. PREPARACIÓ INICIAL ---
            Image imgComponent = imatgeIngredientAnim.GetComponent<Image>();
            Vector2 posicioCentreInicial = imatgeIngredientAnim.anchoredPosition; // Posició configurada a l'escena
            Vector2 posicioIniciAparicio = posicioCentreInicial - new Vector2(0f, desplatamentAparicioY);
            Vector3 escalaOriginalText = Vector3.one;

            // Configurem l'ingredient invisible (alpha 0) i una mica més avall
            imgComponent.sprite = spriteIngredient;
            imatgeIngredientAnim.anchoredPosition = posicioIniciAparicio;
            imatgeIngredientAnim.localScale = escalaInicialIngredient;
            Color colorIngredient = imgComponent.color;
            colorIngredient.a = 0f;
            imgComponent.color = colorIngredient;

            // Configurem el text ocult
            textIngredientAnim.text = "Nou ingredient desbloquejat";
            textIngredientAnim.maxVisibleCharacters = 0;
            textIngredientAnim.transform.localScale = escalaOriginalText;

            // Configurem el fons fosc (reutilitzem el que ja tens)
            Color colorFons = fonsNegreDesbloqueigIngredient.color;
            colorFons.a = 150f / 255f;
            fonsNegreDesbloqueigIngredient.color = colorFons;

            fonsNegreDesbloqueigIngredient.gameObject.SetActive(true);
            imatgeIngredientAnim.gameObject.SetActive(true);
            textIngredientAnim.gameObject.SetActive(true);

            // --- 2. APARICIÓ DE L'INGREDIENT (Puja una mica + Alpha 0 a 255) ---
            float t = 0f;
            while (t < duradaAparicioIngredient)
            {
                t += Time.deltaTime;
                float percentatge = t / duradaAparicioIngredient;
                // Corba suau perquè frene al arribar al centre
                float corba = 1f - Mathf.Pow(1f - percentatge, 3f);

                imatgeIngredientAnim.anchoredPosition = Vector2.Lerp(posicioIniciAparicio, posicioCentreInicial, corba);
                colorIngredient.a = Mathf.Lerp(0f, 1f, percentatge);
                imgComponent.color = colorIngredient;

                yield return null;
            }
            imatgeIngredientAnim.anchoredPosition = posicioCentreInicial;
            colorIngredient.a = 1f;
            imgComponent.color = colorIngredient;

            // --- 3. APARICIÓ DEL TEXT (Efecte màquina d'escriure) ---
            textIngredientAnim.ForceMeshUpdate();
            int totalCaracters = textIngredientAnim.textInfo.characterCount;
            for (int i = 0; i <= totalCaracters; i++)
            {
                textIngredientAnim.maxVisibleCharacters = i;
                yield return new WaitForSeconds(0.04f);
            }

            // --- 4. ESPERA PER LLEGIR ---
            yield return new WaitForSeconds(tempsLecturaIngredient);

            // --- 5. DESAPARICIÓ DEL TEXT (Efecte pop igual que a la recepta) ---
            t = 0f;
            float duradaPop = 0.15f;
            while (t < duradaPop)
            {
                t += Time.deltaTime;
                textIngredientAnim.transform.localScale = Vector3.Lerp(escalaOriginalText, escalaOriginalText * 1.25f, t / duradaPop);
                yield return null;
            }

            t = 0f;
            float duradaAmagar = 0.2f;
            while (t < duradaAmagar)
            {
                t += Time.deltaTime;
                textIngredientAnim.transform.localScale = Vector3.Lerp(escalaOriginalText * 1.25f, Vector3.zero, t / duradaAmagar);
                yield return null;
            }
            textIngredientAnim.gameObject.SetActive(false);

            // --- 6. IMPULS AMUNT (+25 en Y i escala x1.2) ---
            Vector2 posicioImpuls = posicioCentreInicial + new Vector2(0f, impulsAmuntY);
            Vector3 escalaMaxima = escalaInicialIngredient * escalaImpuls;

            t = 0f;
            while (t < duradaImpuls)
            {
                t += Time.deltaTime;
                float percentatge = t / duradaImpuls;
                // Corba Ease-Out: puja ràpid al principi i frena a dalt
                float corba = 1f - Mathf.Pow(1f - percentatge, 2f);

                imatgeIngredientAnim.anchoredPosition = Vector2.Lerp(posicioCentreInicial, posicioImpuls, corba);
                imatgeIngredientAnim.localScale = Vector3.Lerp(escalaInicialIngredient, escalaMaxima, corba);

                yield return null;
            }

            // --- 7. CAIGUDA RÀPIDA CAP ABAIX + ES FA PETIT + FADE OUT DEL FONS ---
            Vector2 posicioDestiAvall = new Vector2(posicioCentreInicial.x, posicioCaigudaFinalY);
            Vector3 escalaFinal = escalaInicialIngredient * escalaFinalCaiguda;
            float alphaInicialFons = colorFons.a;

            t = 0f;
            while (t < duradaCaiguda)
            {
                t += Time.deltaTime;
                float percentatge = t / duradaCaiguda;
                // Corba Ease-In (gravetat): comença lent i accelera cap avall
                float corba = percentatge * percentatge;

                imatgeIngredientAnim.anchoredPosition = Vector2.Lerp(posicioImpuls, posicioDestiAvall, corba);
                imatgeIngredientAnim.localScale = Vector3.Lerp(escalaMaxima, escalaFinal, corba);

                // El fons fosc desapareix mentre cau l'ingredient
                colorFons.a = Mathf.Lerp(alphaInicialFons, 0f, percentatge);
                fonsNegreDesbloqueigIngredient.color = colorFons;

                yield return null;
            }

            // --- 8. NETEJA I RESTAURACIÓ PER A LA PRÒXIMA VEGADA ---
            imatgeIngredientAnim.gameObject.SetActive(false);
            fonsNegreDesbloqueigIngredient.gameObject.SetActive(false);
            imatgeIngredientAnim.anchoredPosition = posicioCentreInicial;
            imatgeIngredientAnim.localScale = escalaInicialIngredient;

            gameManager.animacioEnProces = false;
        }
    }
}
