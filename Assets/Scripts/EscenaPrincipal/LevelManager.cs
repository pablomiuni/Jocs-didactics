using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


namespace UnDiaAlBosc
{
    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private List<Sprite> llistaFons;
        [SerializeField] private List<NivellSO> llistaNivells;

        [SerializeField] private Image fonsSprite;
        [SerializeField] private RectTransform fonsTamany;

        [SerializeField] private AnimationManager animationManager;


        void Start()
        {
            if (fonsSprite == null || fonsTamany == null)
            {
                Debug.LogError("L'Image del fons o el RectTransform no estan assignats al LevelManager.");
                return;
            }
            fonsTamany.sizeDelta = new Vector2(1920f, 1080f);
            //Vector2(Screen.width, Screen.height) per a adaptar-la a qualsevol resolució de pantalla
            //crec q lo de la resolució de la pantalla se pot fer desde el propi canvas en Unity
        }

        public void canviarFons(int i)
        {
            if (llistaFons != null && i >= 0 && i < llistaFons.Count)
            {
                fonsSprite.sprite = llistaFons[i];
            }
            else
            {
                Debug.LogWarning("No hi ha més fons a la llista.");
            }
        }

        public void iniciarDia()
        {
            canviarFons(0);
            //iniciar conversa inicial (ciutat)
            //quan s'acabe la conversa, canviar fons a bosc
            //iniciar conversa de bosc entre els amics
            //Mostrar el mostrador
            //1r nivell (tutorial)
        }

        //Gestió de nivells
        public void nouNivell(int i)
        {
            if (llistaNivells != null && i >= 0 && i < llistaNivells.Count)
            {
                NivellSO nivell = llistaNivells[i];
                if (nivell.clientNivell != null) 
                {
                    animationManager.ConfigurarClient(nivell.clientNivell.ImatgeP);
                }

                animationManager.vindreClient(() =>
                {
                    DialegManager.Instance.IniciarDialeg(nivell.convDemanda, OnDemandaFinalitzada);
                });

                //desactivar botons de canvi de pantalla
            }
            else Debug.LogWarning("No hi ha més nivells a la llista.");
        }

        public void OnDemandaFinalitzada()
        {
            //Activar botons de canvi de pantalla
            //El dialeg se oculta directament en DialegManager
            //Esperar a que el jugador clique el botó de emplatar o despres de emplatar clicar el de tornar al mostrador
            //Després activar una segona conversa
        }

        //funció per a iniciar la conversa de la valoració
        //una vegada acabe la conversa se pot fer animació de client marxant i després canviar al següent nivell
    }
}
