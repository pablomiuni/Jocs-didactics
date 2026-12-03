using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class EfecteMaquinaEscriure : MonoBehaviour
{
    [Header("Ajustos d'Escriptura")]
    [SerializeField] private float velocitatEntreLletres = 0.04f;
    [SerializeField] private bool reproduirAlActivar = false;

    [Header("Ajustos de So")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soLletra;
    [SerializeField][Range(0f, 0.5f)] private float variacioTo = 0.1f;

    private TMP_Text componentText;
    private Coroutine corrutinaActual;

    public bool EstaEscrivint { get; private set; }

    private void Awake()
    {
        componentText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (reproduirAlActivar && !string.IsNullOrEmpty(componentText.text))
        {
            IniciarEscritura(componentText.text);
        }
    }

    public void IniciarEscritura(string nouText)
    {
        if (corrutinaActual != null) StopCoroutine(corrutinaActual);
        corrutinaActual = StartCoroutine(AnimarText(nouText));
    }

    public void CompletarDeCop()
    {
        if (corrutinaActual != null) StopCoroutine(corrutinaActual);
        componentText.maxVisibleCharacters = componentText.textInfo.characterCount;
        EstaEscrivint = false;
    }

    private IEnumerator AnimarText(string text)
    {
        EstaEscrivint = true;
        componentText.text = text;
        componentText.maxVisibleCharacters = 0;
        componentText.ForceMeshUpdate();

        int total = componentText.textInfo.characterCount;
        for (int i = 0; i <= total; i++)
        {
            componentText.maxVisibleCharacters = i;

            // Reproduïm el so només si el caràcter actual no és un espai en blanc
            if (i > 0 && i <= total)
            {
                char caracterActual = componentText.textInfo.characterInfo[i - 1].character;
                if (!char.IsWhiteSpace(caracterActual))
                {
                    ReproduirSoLletra();
                }
            }

            yield return new WaitForSeconds(velocitatEntreLletres);
        }

        EstaEscrivint = false;
    }

    private void ReproduirSoLletra()
    {
        if (audioSource != null && soLletra != null)
        {
            audioSource.pitch = 1f + Random.Range(-variacioTo, variacioTo);
            audioSource.PlayOneShot(soLletra);
        }
    }
}