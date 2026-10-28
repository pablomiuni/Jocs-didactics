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


        void Start()
        {
            if (fonsSprite == null || fonsTamany == null)
            {
                Debug.LogError("L'Image del fons o el RectTransform no estan assignats al LevelManager.");
                return;
            }
            fonsTamany.sizeDelta = new Vector2(1920f, 1080f);
            //Vector2(Screen.width, Screen.height) per a adaptar-la a qualsevol resolució de pantalla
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

        public void nouNivell()
        {

        }

        public void iniciarDia()
        {
            canviarFons(0);
        }
    }
}
