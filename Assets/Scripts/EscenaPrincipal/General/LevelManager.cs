using UnityEngine;
using System.Collections.Generic;

/*
------------------------------------------------------------------------
AVÍS IMPORTANT

el nom dels fondos se posa amb minúscules
------------------------------------------------------------------------
*/

namespace SistemaDialogo
{
    [System.Serializable]
    public struct FondoInfo
    {
        public string nombre;
        public Sprite sprite;
    }

    public class LevelManager : MonoBehaviour
    {
        [SerializeField] private List<FondoInfo> listaFondos;

        //Els diccionaris no se poden mostrar en l'inspector, per això que passa açò
        private Dictionary<string, Sprite> diccionarioFondos = new Dictionary<string, Sprite>();

        [SerializeField] private SpriteRenderer fons;

        void Awake()
        {
            foreach (var item in listaFondos)
            {
                if (!diccionarioFondos.ContainsKey(item.nombre))
                {
                    diccionarioFondos.Add(item.nombre, item.sprite);
                }
            }
        }

        public void canviarFons(string s)
        {
            // Ho pose en minúscules
            string nombreFondo = s.ToLower();

            if (diccionarioFondos.ContainsKey(nombreFondo))
            {
                if (fons != null)
                {
                    fons.sprite = diccionarioFondos[nombreFondo];
                }
            }
        }
    }
}
