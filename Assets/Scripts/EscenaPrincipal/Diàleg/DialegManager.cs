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
                textDialeg.text = FormatearTexto(tornDialeg.LiniaDialeg);
                yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0));
                yield return null;
            }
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
            
            textoFormateado = textoFormateado.Replace("[v]", "<color=#1EB019><b>")
                                             .Replace("[/v]", "</b></color>")
                                             .Replace("[r]", "<color=#BA2D1A><b>")
                                             .Replace("[/r]", "</b></color>")
                                             .Replace("[g]", "<color=#AB9B11><b>")
                                             .Replace("[/g]", "</b></color>");

            textoFormateado = textoFormateado.Replace("{icono_carn}", "<sprite name=\"carn\" tint=0>")
                                             .Replace("{icono_pa}", "<sprite name=\"pa\" tint=0>")
                                             .Replace("{icono_tomaca}", "<sprite name=\"tomaca\" tint=0>")
                                             .Replace("{icono_arròs}", "<sprite name=\"arròs\" tint=0>")
                                             .Replace("{icono_bajoca}", "<sprite name=\"bajoca\" tint=0>")
                                             .Replace("{icono_ou}", "<sprite name=\"ou\" tint=0>")
                                             .Replace("{icono_pasta}", "<sprite name=\"pasta\" tint=0>")
                                             .Replace("{icono_ceba}", "<sprite name=\"ceba\" tint=0>")
                                             .Replace("{icono_llet}", "<sprite name=\"llet\" tint=0>")
                                             .Replace("{icono_farina}", "<sprite name=\"farina\" tint=0>")
                                             .Replace("{icono_poma}", "<sprite name=\"poma\" tint=0>")
                                             .Replace("{icono_creïlla}", "<sprite name=\"creïlla\" tint=0>")
                                             .Replace("{icono_llima}", "<sprite name=\"llima\" tint=0>")
                                             .Replace("{icono_peix}", "<sprite name=\"peix\" tint=0>")
                                             .Replace("{icono_nori}", "<sprite name=\"nori\" tint=0>");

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
                fotoPersonatge1.sprite = personatge.ImatgeP;
                Personatge1.sizeDelta = new Vector2(750, 750);
                fotoPersonatge1.color = new Color32(255, 255, 255, 255);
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
                fotoPersonatge2.sprite = personatge.ImatgeP;
                Personatge2.sizeDelta = new Vector2(750, 750);
                fotoPersonatge2.color = new Color32(255, 255, 255, 255);
            }
            else if (personatge.Costat == 2)
            {
                siguientRecuadreNom.SetActive(true);
                nomPersonatge1.text = personatge.NomP;
            }
        }

        public void LimpiarDialeg()
        {
            textDialeg.text = string.Empty;
            recuadreNom1.SetActive(false);
            recuadreNom2.SetActive(false);
            fotoPersonatge1.color = new Color32(123, 123, 123, 255);
            fotoPersonatge2.color = new Color32(123, 123, 123, 255);
            Personatge1.sizeDelta = new Vector2(700, 700);
            Personatge2.sizeDelta = new Vector2(700, 700);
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

    }
}
