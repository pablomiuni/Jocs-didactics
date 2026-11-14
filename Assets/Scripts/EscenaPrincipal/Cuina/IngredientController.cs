using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnDiaAlBosc
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(CanvasGroup))]
    public class IngredientController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Gestor del Plat")]
        [SerializeField] public DishManager platManager;

        [Header("Paràmetres")]
        [SerializeField] public IngredientSO ingredient;

        [Tooltip("Distància màxima (en píxels) per a detectar si l'ingredient està a prop d'un slot.")]
        [SerializeField] public float distanciaDeteccioSlot = 1.1f;

        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Canvas parentCanvas;

        private Transform pareOriginal;

        public int SlotActualIndex { get; private set; } = -1;
        public bool EstavaAlPlat => SlotActualIndex != -1;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            parentCanvas = GetComponentInParent<Canvas>();
        }

        private void Start()
        {
            pareOriginal = transform.parent;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (platManager != null && platManager.IngredientsBloquejats) return;

            canvasGroup.blocksRaycasts = false;
            // Eliminat SetAsLastSibling() perquè no es desordeni el Grid ni es vegi per sobre del llibre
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

            if (pareOriginal != null)
            {
                // Forcem al GridLayoutGroup a recalcular la posició d'aquest fill amb el seu Padding
                LayoutRebuilder.ForceRebuildLayoutImmediate(pareOriginal as RectTransform);
            }
        }
    }
}