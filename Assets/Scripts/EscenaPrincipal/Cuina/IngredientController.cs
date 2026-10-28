using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnDiaAlBosc
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(CanvasGroup))]
    public class IngredientController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Configuració")]
        [Tooltip("Assigna aquí els 3 llocs/slots del plat on es pot soltar l'ingredient.")]
        [SerializeField] private RectTransform[] slotsDelPlat;
        [SerializeField] private Button botoEmplatar;

        [Tooltip("Distància màxima (en píxels) per a detectar si l'ingredient està a prop d'un slot.")]
        [SerializeField] private float distanciaDeteccioSlot = 100f;

        [Header("Referencia Plat Final")]
        [SerializeField] private GameObject platFinal;

        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Canvas parentCanvas;

        private Vector2 posicioInicialAnchor;
        private Transform pareOriginal;

        private int slotActualIndex = -1;

        // VARIABLES ESTÀTIQUES (Compartides per TOTS els ingredients)
        private static int ingredientsAlPlat = 0;
        private static IngredientController[] ingredientsEnSlots = new IngredientController[3];

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            parentCanvas = GetComponentInParent<Canvas>();
        }

        private void Start()
        {
            posicioInicialAnchor = rectTransform.anchoredPosition;
            pareOriginal = transform.parent;

            if (botoEmplatar != null)
            {
                botoEmplatar.interactable = false;
            }
        }

        public void emplatar()
        {
            if (platFinal != null)
            {
                platFinal.SetActive(true);
            }

            // Tornem tots els ingredients colocats a la taula
            for (int i = 0; i < ingredientsEnSlots.Length; i++)
            {
                if (ingredientsEnSlots[i] != null)
                {
                    ingredientsEnSlots[i].TornarAPosicioInicialDirecte();
                }
            }

            // Reiniciem l'estat global
            ingredientsAlPlat = 0;
            ActualitzarBoto();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Bloquegem els Raycasts de la pròpia imatge per no interferir en la detecció del ratolí
            canvasGroup.blocksRaycasts = false;

            // Perquè la imatge es veja per damunt de tot mentre s'arrastra
            transform.SetAsLastSibling();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (parentCanvas != null)
            {
                rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            canvasGroup.blocksRaycasts = true;

            int slotMesApropat = BuscarSlotMesApropat();
            bool estavaAlPlat = (slotActualIndex != -1);

            if (slotMesApropat != -1)
            {
                // CAS A: Soltem en un slot vàlid

                // Si l'slot destí té UN ALTRE ingredient, el retornem a la taula
                if (ingredientsEnSlots[slotMesApropat] != null && ingredientsEnSlots[slotMesApropat] != this)
                {
                    ingredientsEnSlots[slotMesApropat].TornarAPosicioInicialDirecte();
                    ingredientsAlPlat--;
                }

                // Si aquest ingredient venia de la taula (no estava al plat), incrementem el comptador
                if (!estavaAlPlat)
                {
                    ingredientsAlPlat++;
                }

                ColocarEnSlot(slotMesApropat);
            }
            else
            {
                // CAS B: Soltem FORA de cap slot

                TornarAPosicioInicialDirecte();

                // Només restem si realment provenia del plat
                if (estavaAlPlat)
                {
                    ingredientsAlPlat--;
                }
            }

            ActualitzarBoto();
        }

        private int BuscarSlotMesApropat()
        {
            int slotMesApropat = -1;
            float distanciaMesCurta = distanciaDeteccioSlot;

            for (int i = 0; i < slotsDelPlat.Length; i++)
            {
                if (slotsDelPlat[i] == null) continue;

                float distancia = Vector2.Distance(rectTransform.position, slotsDelPlat[i].position);

                if (distancia < distanciaMesCurta)
                {
                    distanciaMesCurta = distancia;
                    slotMesApropat = i;
                }
            }

            return slotMesApropat;
        }

        private void ColocarEnSlot(int indexSlot)
        {
            // Si ja estava en un altre slot del plat, alliberem l'slot antic
            if (slotActualIndex != -1 && slotActualIndex != indexSlot)
            {
                ingredientsEnSlots[slotActualIndex] = null;
            }

            slotActualIndex = indexSlot;
            ingredientsEnSlots[indexSlot] = this;
            rectTransform.position = slotsDelPlat[indexSlot].position;
        }

        public void TornarAPosicioInicialDirecte()
        {
            if (slotActualIndex != -1)
            {
                ingredientsEnSlots[slotActualIndex] = null;
                slotActualIndex = -1;
            }

            transform.SetParent(pareOriginal);
            rectTransform.anchoredPosition = posicioInicialAnchor;
        }

        private void ActualitzarBoto()
        {
            if (botoEmplatar != null)
            {
                botoEmplatar.interactable = (ingredientsAlPlat == 3);
            }
        }
    }
}