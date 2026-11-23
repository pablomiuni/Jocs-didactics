using UnityEngine;

namespace UnDiaAlBosc
{
    public class PawController : MonoBehaviour
    {
        [Header("Referencias de les potes")]
    [SerializeField] private Transform leftPaw;
    [SerializeField] private Transform rightPaw;

    [Header("Ajustes de movimiento")]
    [SerializeField] private float followSpeed = 15f;
    [SerializeField] private float returnSpeed = 8f;

    private Vector3 leftOriginPos;
    private Vector3 rightOriginPos;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        
        // Guardamos las posiciones iniciales de reposo
        leftOriginPos = leftPaw.position;
        rightOriginPos = rightPaw.position;
    }

    void Update()
    {
        // 1. Obtener la posición del ratón en el mundo 2D
        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f; // Aseguramos que se mantenga en el plano 2D

        // 2. Comprobar en qué mitad de la pantalla está el ratón
        bool isMouseOnLeft = mouseScreenPos.x < (Screen.width * 0.5f);

        if (isMouseOnLeft)
        {
            // La izquierda sigue al ratón, la derecha vuelve a su origen
            MovePaw(leftPaw, mouseWorldPos, followSpeed);
            MovePaw(rightPaw, rightOriginPos, returnSpeed);
        }
        else
        {
            // La derecha sigue al ratón, la izquierda vuelve a su origen
            MovePaw(rightPaw, mouseWorldPos, followSpeed);
            MovePaw(leftPaw, leftOriginPos, returnSpeed);
        }
    }

    private void MovePaw(Transform paw, Vector3 targetPos, float speed)
    {
        // Lerp hace que el movimiento y el retorno sean suaves y no teletransporten
        paw.position = Vector3.Lerp(paw.position, targetPos, speed * Time.deltaTime);
    }
    }
}
