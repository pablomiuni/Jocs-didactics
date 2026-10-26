using UnityEngine;

namespace UnDiaAlBosc
{
    [RequireComponent(typeof(Collider2D))]
    public class IngredientController : MonoBehaviour
    {
        public bool estaSentArrossegat { get; private set; } = false;

        private Vector3 offset;
        private Vector3 posInicial;
        private Camera mainCamera;
        private DishSlot llocActual;

        private void Start()
        {
            mainCamera = Camera.main;
        }

        private void OnMouseDown()
        {
            estaSentArrossegat = true;

            if (llocActual != null)
            {
                llocActual.BuidarLloc();
                llocActual = null;
            }

            offset = transform.position - GetMouseWorldPos();
        }

        private void OnMouseDrag()
        {
            transform.position = GetMouseWorldPos() + offset;
        }

        private void OnMouseUp()
        {
            estaSentArrossegat = false;

            Invoke(nameof(ComprovarSiTeLloc), 0.05f);
        }

        private void ComprovarSiTeLloc()
        {
            if (llocActual == null && posInicial != null)
            {
                transform.position = posInicial;
            }
        }

        public void AssignarLloc(DishSlot nouLloc)
        {
            llocActual = nouLloc;
        }

        private Vector3 GetMouseWorldPos()
        {
            Vector3 mousePoint = Input.mousePosition;
            mousePoint.z = mainCamera.WorldToScreenPoint(transform.position).z;
            return mainCamera.ScreenToWorldPoint(mousePoint);
        }
    }
}