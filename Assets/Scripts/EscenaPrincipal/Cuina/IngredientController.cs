using UnityEngine;
using UnityEngine.EventSystems;

namespace UnDiaAlBosc
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(CanvasGroup))]
    public class IngredientController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Gestor del Plat")]
        [SerializeField] private DishManager platManager;

        [Header("Paràmetres")]
        [SerializeField] public IngredientSO ingredient;

        [Tooltip("Distància màxima (en píxels) per a detectar si l'ingredient està a prop d'un slot.")]
        [SerializeField] private float distanciaDeteccioSlot = 1.1f;

        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Canvas parentCanvas;

        private Vector2 posicioInicialAnchor;
        private Transform pareOriginal;

        public int SlotActualIndex { get; private set; } = -1; // qualsevol pot vore el valor,
                                                               // pero sols se canvia des de aquesta clase

        public bool EstavaAlPlat => SlotActualIndex != -1;     // significa que quan es canvia el valor de 
                                                               // la variable, es canvia automaticament EstavaAlPlat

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
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Si el plat està bloquejat (emplatat), no permetem arrossegar
            if (platManager != null && platManager.IngredientsBloquejats) return;

            canvasGroup.blocksRaycasts = false;
            transform.SetAsLastSibling();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (platManager != null && platManager.IngredientsBloquejats) return;

            if (parentCanvas != null)
            {
                rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (platManager != null && platManager.IngredientsBloquejats) return;

            canvasGroup.blocksRaycasts = true;

            int slotMesApropat = BuscarSlotMesApropat();

            if (slotMesApropat != -1 && platManager != null)
            {
                platManager.IntentarColocarIngredient(this, slotMesApropat);
            }
            else
            {
                if (EstavaAlPlat && platManager != null)
                {
                    platManager.TreureIngredientDelPlat(this);
                }
                TornarAPosicioInicial();
            }
        }

        private int BuscarSlotMesApropat()
        {
            if (platManager == null || platManager.SlotsDelPlat == null) return -1;

            int slotMesApropat = -1;
            float distanciaMesCurta = distanciaDeteccioSlot;
            RectTransform[] slots = platManager.SlotsDelPlat;

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null) continue;

                float distancia = Vector2.Distance(rectTransform.position, slots[i].position);

                if (distancia < distanciaMesCurta)
                {
                    distanciaMesCurta = distancia;
                    slotMesApropat = i;
                }
            }

            return slotMesApropat;
        }

        public void AssignarSlot(int indexSlot, Vector3 posicioWorld)
        {
            SlotActualIndex = indexSlot;
            rectTransform.position = posicioWorld;
        }

        public void NetejarSlot()
        {
            SlotActualIndex = -1;
        }

        public void TornarAPosicioInicial()
        {
            SlotActualIndex = -1;
            transform.SetParent(pareOriginal);
            rectTransform.anchoredPosition = posicioInicialAnchor;
        }
    }
}