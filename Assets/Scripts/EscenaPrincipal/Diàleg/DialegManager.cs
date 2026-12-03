using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnDiaAlBosc
{
    public class DialegManager : MonoBehaviour
    {
        //DialegUI
        [SerializeField] private RectTransform caixaDialeg;
        [SerializeField] private RectTransform Personatge1;
        [SerializeField] private RectTransform Personatge2;
        [SerializeField] private Image fotoPersonatge1;
        [SerializeField] private Image fotoPersonatge2;
        [SerializeField] private GameObject recuadreNom1;
        [SerializeField] private GameObject recuadreNom2;
        [SerializeField] private TextMeshProUGUI nomPersonatge1;
        [SerializeField] private TextMeshProUGUI nomPersonatge2;
        [SerializeField] private TextMeshProUGUI textDialeg;
        [SerializeField] private EfecteMaquinaEscriure maquinaEscriure;

        private string nomJugador;

        private Queue<DialogoTurno> tornDialegCua;

        private GameObject siguientRecuadreNom;

        private void Awake()
        {
            OcultarDialeg();
        }

        public void SetNombreJugador(string nouNom)
        {
            nomJugador = nouNom.Trim();
        }

        public void canviarReferenciesDialeg(GameObject canvaPersonatge1, GameObject canvaPersonatge2)
        {
            Personatge1 = canvaPersonatge1.GetComponent<RectTransform>();
            Personatge2 = canvaPersonatge2.GetComponent<RectTransform>();
            fotoPersonatge1 = canvaPersonatge1.GetComponent<Image>();
            fotoPersonatge2 = canvaPersonatge2.GetComponent<Image>();
        }

        public void IniciarDialeg(ConversacionSO conversacio, Action alFinalizar = null)
        {
            tornDialegCua = new Queue<DialogoTurno>(conversacio.TornDialegLlista);
            StartCoroutine(DialogoCoroutine(alFinalizar));
        }

        private IEnumerator DialogoCoroutine(Action alFinalitzar)
        {
            MostrarDialeg();
            int totalDialegs = tornDialegCua.Count;
            while (tornDialegCua.Count > 0)
            {
                if (tornDialegCua.Count == totalDialegs)
                {
                    siguientRecuadreNom = recuadreNom2;
                }
                DialogoTurno tornDialeg = tornDialegCua.Dequeue();
                LimpiarDialeg();
                SetPersonatge(tornDialeg.Personatge);

                string textProcessat = FormatearTexto(tornDialeg.LiniaDialeg);
                maquinaEscriure.IniciarEscritura(textProcessat);

                yield return null;

                while (maquinaEscriure.EstaEscrivint)
                {
                    if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                    {
                        maquinaEscriure.CompletarDeCop();
                    }
                    yield return null;
                }

                yield return null;
                yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0));
                yield return null;
            }

            fotoPersonatge2.color = Color.white;
            OcultarDialeg();
            alFinalitzar?.Invoke();
        }

        private string FormatearTexto(string textoOriginal)
        {
            if (string.IsNullOrEmpty(textoOriginal)) return string.Empty;

            string textoFormateado = textoOriginal;

            textoFormateado = textoFormateado.Replace("{input name}", nomJugador)
                                             .Replace("{input name:upper}", nomJugador.ToUpper())
                                             .Replace("{input name:lower}", nomJugador.ToLower())
                                             .Replace("{input name:capitalize}", char.ToUpper(nomJugador[0]) + nomJugador.Substring(1).ToLower());
        
            textoFormateado = textoFormateado.Replace("{carn}","<color=#BA2D1A><b>carn</b></color><sprite name=\"carn\" tint=0>")
                                             .Replace("{pa}", "<color=#AB9B11><b>pa</b></color><sprite name=\"pa\" tint=0>")
                                             .Replace("{tomaques}", "<color=#1EB019><b>tomaques</b></color><sprite name=\"tomaca\" tint=0>")
                                             .Replace("{arròs}", "<color=#AB9B11><b>arròs</b></color><sprite name=\"arròs\" tint=0>")
                                             .Replace("{bajoques}", "<color=#1EB019><b>bajoques</b></color><sprite name=\"bajoca\" tint=0>")
                                             .Replace("{ous}", "<color=#BA2D1A><b>ous</b></color><sprite name=\"ou\" tint=0>")
                                             .Replace("{pasta}", "<color=#AB9B11><b>pasta</b></color><sprite name=\"pasta\" tint=0>")
                                             .Replace("{cebes}", "<color=#1EB019><b>cebes</b></color><sprite name=\"ceba\" tint=0>")
                                             .Replace("{llet}", "<color=#BA2D1A><b>llet</b></color><sprite name=\"llet\" tint=0>")
                                             .Replace("{farina}", "<color=#AB9B11><b>farina</b></color><sprite name=\"farina\" tint=0>")
                                             .Replace("{pomes}", "<color=#1EB019><b>pomes</b></color><sprite name=\"poma\" tint=0>")
                                             .Replace("{poma}", "<color=#1EB019><b>poma</b></color><sprite name=\"poma\" tint=0>")
                                             .Replace("{creïlles}", "<color=#AB9B11><b>creïlles</b></color><sprite name=\"creïlla\" tint=0>")
                                             .Replace("{llimes}", "<color=#1EB019><b>llimes</b></color><sprite name=\"llima\" tint=0>")
                                             .Replace("{peix}", "<color=#BA2D1A><b>peix</b></color><sprite name=\"peix\" tint=0>")
                                             .Replace("{nori}", "<color=#1EB019><b>nori</b></color><sprite name=\"nori\" tint=0>");

            return textoFormateado;
        }

        public void SetPersonatge(DialogoPersonaje personatge)
        {
            if (personatge == null) return;
            if (personatge.Costat == 0)
            {
                recuadreNom1.SetActive(true);
                siguientRecuadreNom = recuadreNom2;
                nomPersonatge1.text = personatge.NomP;
                if (personatge.NomP != "Tu")
                {
                    fotoPersonatge1.sprite = personatge.ImatgeP;
                    Personatge1.sizeDelta = new Vector2(950, 950);
                    fotoPersonatge1.color = new Color32(255, 255, 255, 255);
                }
            }
            else if (personatge.Costat == 1)
            {
                if (Personatge2 != null)
                {
                    Personatge2.gameObject.SetActive(true);
                }
                recuadreNom2.SetActive(true);
                siguientRecuadreNom = recuadreNom1;
                nomPersonatge2.text = personatge.NomP;
                if (personatge.NomP != "Tu")
                {
                    fotoPersonatge2.sprite = personatge.ImatgeP;
                    Personatge2.sizeDelta = new Vector2(950, 950);
                    fotoPersonatge2.color = new Color32(255, 255, 255, 255);
                }
            }
        }

        public void LimpiarDialeg()
        {
            textDialeg.text = string.Empty;
            recuadreNom1.SetActive(false);
            recuadreNom2.SetActive(false);
            fotoPersonatge1.color = new Color32(123, 123, 123, 255);
            fotoPersonatge2.color = new Color32(123, 123, 123, 255);
            Personatge1.sizeDelta = new Vector2(900, 900);
            Personatge2.sizeDelta = new Vector2(900, 900);
        }

        public void MostrarDialeg()
        {
            caixaDialeg.gameObject.SetActive(true);
        }

        public void OcultarDialeg()
        {
            caixaDialeg.gameObject.SetActive(false);
            fotoPersonatge1.color = new Color32(255, 255, 255, 255);
        }

        public void AsegurarMarxaClient(Sprite ramon, Sprite client)
        {
            fotoPersonatge1.sprite = client;
            fotoPersonatge2.sprite = ramon;
        }

        public void ColocarPersonatges(Sprite s)
        {
            fotoPersonatge1.rectTransform.anchoredPosition = new Vector2(
                90f,
                fotoPersonatge1.rectTransform.anchoredPosition.y
            );
            fotoPersonatge1.sprite = s;
        }
    }
}
