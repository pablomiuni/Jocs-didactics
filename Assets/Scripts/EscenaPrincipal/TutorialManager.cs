using System.Collections.Generic;
using UnityEngine;

namespace UnDiaAlBosc
{
    public class TutorialManager : MonoBehaviour
    {
        [Header("Canva Mostrador")]
        [SerializeField] private GameObject panelTutorialMostrador;

        [Header("Canva Taulell")]
        [SerializeField] private GameObject panelTutorialTaulell;
        [SerializeField] private Transform canvasPrincipal; // Referencia al Canvas raíz donde se pondrá el objeto en primer plano
        
        [Header("Elements del Tutorial")]
        [SerializeField] private GameObject[] recuadresTextos;
        [SerializeField] private GameObject[] objectesMostrar;

        public bool tutorialComençat = false;

        // Colas para gestionar la secuencia
        private Queue<GameObject> cuaTextos = new Queue<GameObject>();
        private Queue<GameObject> cuaObjectes = new Queue<GameObject>();

        // Variables para recordar el estado del paso actual y restaurarlo después
        private GameObject textActual;
        private GameObject objecteActual;
        private Transform pareOriginalObjecte;
        private int indexJerarquiaOriginal;

        private bool tutorialActiu = false;

        void Start()
        {
            panelTutorialMostrador.SetActive(false);
            panelTutorialTaulell.SetActive(false);

            // Aseguramos que todos los cuadros de texto empiecen desactivados
            foreach (GameObject text in recuadresTextos)
            {
                if (text != null) text.SetActive(false);
            }
        }

        void Update()
        {
            // Si el tutorial está en marcha y el jugador pulsa Espacio, avanzamos al siguiente paso
            if (tutorialActiu && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
            {
                MostrarSeguentPas();
            }
        }

        public void ActivarPanelMostrador(bool activar)
        {
            tutorialComençat = true;
            panelTutorialMostrador.SetActive(activar);
        }

        public void ComençarSequenciaTutorial()
        {
            // Rellenamos las colas con los elementos configurados en el Inspector
            cuaTextos.Clear();
            cuaObjectes.Clear();

            for (int i = 0; i < recuadresTextos.Length; i++)
            {
                cuaTextos.Enqueue(recuadresTextos[i]);
                
                // Comprobamos que haya un objeto correspondiente en esa posición (puede ser null si en algún paso no hay objeto que destacar)
                GameObject obj = (i < objectesMostrar.Length) ? objectesMostrar[i] : null;
                cuaObjectes.Enqueue(obj);
            }

            panelTutorialTaulell.SetActive(true);
            tutorialActiu = true;

            // Ejecutamos el primer paso automáticamente
            MostrarSeguentPas();
        }

        public void MostrarSeguentPas()
        {
            // 1. Limpiamos y restauramos el paso anterior si existía
            RestaurarPasAnterior();

            // 2. Comprobamos si quedan elementos en la cola
            if (cuaTextos.Count > 0)
            {
                textActual = cuaTextos.Dequeue();
                objecteActual = cuaObjectes.Dequeue();

                // Mostramos el recuadro de texto
                if (textActual != null)
                {
                    textActual.SetActive(true);
                }

                // Movemos el objeto a destacar a la primera capa visual del Canvas
                if (objecteActual != null)
                {
                    // Guardamos su ubicación original en la jerarquía
                    pareOriginalObjecte = objecteActual.transform.parent;
                    indexJerarquiaOriginal = objecteActual.transform.GetSiblingIndex();

                    // Lo movemos al Canvas principal (si se asignó) y lo ponemos el último en la jerarquía (se dibuja encima de todo)
                    if (canvasPrincipal != null)
                    {
                        objecteActual.transform.SetParent(canvasPrincipal, true);
                    }
                    objecteActual.transform.SetAsLastSibling();
                }
            }
            else
            {
                // 3. Si no quedan más pasos, finalizamos el tutorial
                FinalitzarTutorial();
            }
        }

        private void RestaurarPasAnterior()
        {
            if (textActual != null)
            {
                textActual.SetActive(false);
                textActual = null;
            }

            if (objecteActual != null)
            {
                // Devolvemos el objeto a su padre y posición exacta en la jerarquía original
                if (pareOriginalObjecte != null)
                {
                    objecteActual.transform.SetParent(pareOriginalObjecte, true);
                }
                objecteActual.transform.SetSiblingIndex(indexJerarquiaOriginal);
                
                objecteActual = null;
                pareOriginalObjecte = null;
            }
        }

        private void FinalitzarTutorial()
        {
            tutorialComençat = false;
            tutorialActiu = false;
            panelTutorialTaulell.SetActive(false);
        }
    }
}