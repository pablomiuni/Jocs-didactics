using UnityEngine;
using UnityEngine.UI;

namespace UnDiaAlBosc
{
    [RequireComponent(typeof(Button))]
    public class BotonIniciarDialeg : MonoBehaviour
    {
        [Header("Configuración")]
        [SerializeField] private ConversacionSO conversacio;

        private void Awake()
        {
            // Asigna automáticamente el evento de clic al botón del GameObject
            GetComponent<Button>().onClick.AddListener(OnClickBoton);
        }

        private void OnClickBoton()
        {
            if (conversacio == null)
            {
                Debug.LogWarning("No se ha asignado ninguna ConversacionSO al botón.");
                return;
            }

            if (DialegManager.Instance != null)
            {
                // 1. Inicia el diálogo
                DialegManager.Instance.IniciarDialeg(conversacio);

                // 2. Oculta este botón
                gameObject.SetActive(false);
            }
        }

    }
}
