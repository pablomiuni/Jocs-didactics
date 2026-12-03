using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnDiaAlBosc
{
    public enum FaseJoc
    {
        CiutatDia,
        BoscDia,
        BoscNit,
        CiutatNit
    }

    public class GameManager : MonoBehaviour
    {
        [Header("Canvas Dialeg")]
        [SerializeField] private GameObject canvaNomJugador;
        [SerializeField] private GameObject canvaCinematiques;
        [SerializeField] private GameObject canvaPersonatge1;
        [SerializeField] private GameObject canvaPersonatge2;

        [Header("Canvas Pantalles")]
        [SerializeField] private GameObject canvaMostrador;
        [SerializeField] private GameObject canvaTaulell;

        [Header("Canvas Configuracio")]
        [SerializeField] private GameObject canvaConfiguracio;
        [SerializeField] private GameObject canvaMenuConfiguracio;
        [SerializeField] private GameObject canvaConfiguracioSo;

        [Header("Canvas Configuracio")]
        [SerializeField] private GameObject canvaReceptari;
        [SerializeField] private Image iconaReceptari;
        [SerializeField] private Sprite spriteReceptari;

        [Header("Canvas Botons Canvi Pantalla")]
        [SerializeField] private Button canviaMostradorTaulell;
        [SerializeField] private Button canviaTaulellMostrador;

        [Header("Input Jugador")]
        [SerializeField] private TMP_InputField inputNomJugador;
        [SerializeField] private Button botoConfirmarNom;

        [Header("Managers")]
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private DialegManager dialegManager;
        [SerializeField] private AnimationManager animationManager;
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private AudioManager audioManager;

        [Header("Música")]
        [SerializeField] private AudioClip musicaCiutatDia;
        [SerializeField] private AudioClip musicaBoscDia;

        [Header("Cinemàtiques")]
        [SerializeField] private ConversacionSO convInicial;
        [SerializeField] private ConversacionSO convBosc;
        [SerializeField] private ConversacionSO nitBosc;


        [Header("Estat d'animació (per bloquetjar mecàniques)")]
        [SerializeField] public bool animacioEnProces;

        private bool novaReceptaVista;

        /*
        -----------------------------------------
        FUNCIONS AUXILIARS PER A BOTONS DEL CANVA
        -----------------------------------------
        */

        void Start()
        {
            inputNomJugador.characterLimit = 15;
            botoConfirmarNom.interactable = false;

            inputNomJugador.onValueChanged.AddListener(ValidarNomJugador);

            canvaNomJugador.SetActive(true);
            canvaCinematiques.SetActive(false);
            canvaMostrador.SetActive(false);
            canvaTaulell.SetActive(false);
            canvaConfiguracio.SetActive(false);
            canvaReceptari.SetActive(false);

            novaReceptaVista = false;
            animacioEnProces = false;
        }

        private void OnDestroy()
        {
            // Limpiar el evento al destruir el objeto
            if (inputNomJugador != null)
            {
                inputNomJugador.onValueChanged.RemoveListener(ValidarNomJugador);
            }
        }

        private void ValidarNomJugador(string textActual)
        {
            // El botón solo se activa si hay al menos un carácter que no sea un espacio
            botoConfirmarNom.interactable = !string.IsNullOrWhiteSpace(textActual);
        }

        public void ConfirmarNomJugador()
        {
            // Doble comprobación de seguridad
            if (string.IsNullOrWhiteSpace(inputNomJugador.text)) return;

            dialegManager.SetNombreJugador(inputNomJugador.text);

            canvaNomJugador.SetActive(false);
            canvaCinematiques.SetActive(true);
            canviarFase(FaseJoc.CiutatDia);

            novaReceptaVista = true;
        }

        public void canviarMostradorTaulell(string pantallaDesti)
        {
            string desti = pantallaDesti.ToLower();

            // 1. Desactivem els botons perquè no es puguin clicar durant l'animació
            if (canviaMostradorTaulell != null) canviaMostradorTaulell.interactable = false;
            if (canviaTaulellMostrador != null) canviaTaulellMostrador.interactable = false;

            if (desti == "taulell")
            {
                canvaMostrador.SetActive(true);
                canvaTaulell.SetActive(true);

                animationManager.CanviarMostradorTaulell(true, () =>
                {
                    // Quan acaba l'animació cap al taulell:
                    if (levelManager.mostrarNovaRecepta)
                    {
                        levelManager.AnimacioDesbloquetjarRecepta();

                        animacioEnProces = true;
                        novaReceptaVista = false;
                    }

                    // 2. Reactivem els botons en acabar (o només el contrari)
                    ActualitzarEstatBotons("taulell");

                    if (tutorialManager.tutorialComençat)
                    {
                        tutorialManager.ComençarSequenciaTutorial();
                        tutorialManager.ActivarPanelMostrador(false);
                    }
                });
            }
            else if (desti == "mostrador")
            {
                canvaMostrador.SetActive(true);
                canvaTaulell.SetActive(true);

                animationManager.CanviarMostradorTaulell(false, () =>
                {
                    canvaTaulell.SetActive(false);

                    // 2. Reactivem els botons en acabar
                    ActualitzarEstatBotons("mostrador");
                });
            }
        }

        private void ActualitzarEstatBotons(string pantallaActual)
        {
            if (pantallaActual == "taulell")
            {
                // Si estem al taulell, desactivem el botó d'anar al taulell i activem el de tornar al mostrador
                if (canviaMostradorTaulell != null) canviaMostradorTaulell.interactable = false;
                if (canviaTaulellMostrador != null) canviaTaulellMostrador.interactable = true;
            }
            else
            {
                // Si estem al mostrador, al revés
                if (canviaMostradorTaulell != null) canviaMostradorTaulell.interactable = true;
                if (canviaTaulellMostrador != null) canviaTaulellMostrador.interactable = false;
            }
        }

        // FUNCIONS DE LA CONFIGURACIÓ

        public void activarMenuConfiguracio(bool activar)
        {
            canvaConfiguracio.SetActive(activar);
        }

        public void ActivarTutorial()
        {
            tutorialManager.tutorialComençat = true;
            tutorialManager.ComençarSequenciaTutorial();
            activarMenuConfiguracio(false);
        }

        public void ActivarConfiguracioSo(bool activar)
        {
            canvaMenuConfiguracio.SetActive(!activar);
            canvaConfiguracioSo.SetActive(activar);
        }

        // FUNCIONS DE RECEPTARI

        public void activarReceptari(bool activar)
        {
            if (animacioEnProces) return;

            if (!novaReceptaVista)
            {
                iconaReceptari.sprite = spriteReceptari;
                novaReceptaVista = true;
            }

            if (tutorialManager.tutorialComençat)
            {
                tutorialManager.MostrarSeguentPas(); // Si no ha acabat, ho acaba
            }

            canvaReceptari.SetActive(activar);
        }

        public void canviarFase(FaseJoc novaFase)
        {
            switch (novaFase)
            {
                case FaseJoc.CiutatDia:
                    levelManager.canviarFons(0);
                    if (audioManager != null) audioManager.PlayMusic(musicaCiutatDia);
                    dialegManager.IniciarDialeg(convInicial, marxaAlBosc);
                    break;
                case FaseJoc.BoscDia:
                    levelManager.canviarFons(1);
                    if (audioManager != null) audioManager.PlayMusic(musicaBoscDia);
                    canvaCinematiques.SetActive(true);
                    dialegManager.IniciarDialeg(convBosc, mostrarMostrador);
                    break;
                case FaseJoc.BoscNit:
                    break;
                case FaseJoc.CiutatNit:
                    levelManager.canviarFons(3);
                    break;
                default:
                    Debug.LogWarning("Fase de joc desconeguda: " + novaFase);
                    break;
            }

        }

        public void marxaAlBosc()
        {
            canvaCinematiques.SetActive(false);
            canviarFase(FaseJoc.BoscDia);
        }

        public void mostrarMostrador()
        {
            canvaCinematiques.SetActive(false);
            canvaMostrador.SetActive(true);
            // dialegManager.SetPersonatge(personatgeRamon); igual dsps fa falta
            dialegManager.canviarReferenciesDialeg(canvaPersonatge1, canvaPersonatge2);
            levelManager.Tutorial();
        }
    }
}
