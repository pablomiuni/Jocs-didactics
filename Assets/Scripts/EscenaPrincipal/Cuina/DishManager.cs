using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;

namespace UnDiaAlBosc
{
    public class DishManager : MonoBehaviour
    {
        public event Action OnPlatEntregat;

        [Header("UI & Referències")]
        [SerializeField] private GameObject botoEmplatar;
        [SerializeField] private GameObject platFinal;
        [SerializeField] private GameObject botoEntregar;
        
        [Tooltip("Assigna ací els 3 slots del plat.")]
        [SerializeField] private RectTransform[] slotsDelPlat = new RectTransform[3];

        public NivellSO nivellActual;
        public int estrelles;

        private IngredientController[] ingredientsEnSlots = new IngredientController[3];
        private int ingredientsAlPlatCount = 0;
        private bool ingredientsBloquejats = false;

        public RectTransform[] SlotsDelPlat => slotsDelPlat;
        public bool IngredientsBloquejats => ingredientsBloquejats;

        /*
            La declaració de la variable és equivalent a:
            RectTransform[] SlotsDelPlat(){return slotsDelPlat;}
            I l'altra tb
        */

        private void Start()
        {
            botoEmplatar.SetActive(true);
            ActualitzarBotoEmplatar();
            botoEntregar.SetActive(false);
            estrelles = 0;
        }

        public void IntentarColocarIngredient(IngredientController ingredient, int indexSlot)
        {
            // Si el slot de destí ja té un ingredient diferent, el retornem a la taula
            if (ingredientsEnSlots[indexSlot] != null && ingredientsEnSlots[indexSlot] != ingredient)
            {
                ingredientsEnSlots[indexSlot].TornarAPosicioInicial();
                ingredientsAlPlatCount--;
            }

            // Si l'ingredient venia de la taula (no estava al plat), incrementem el comptador
            if (!ingredient.EstavaAlPlat)
            {
                ingredientsAlPlatCount++;
            }

            // Si venia d'un altre slot del plat, alliberem l'slot antic
            if (ingredient.SlotActualIndex != -1 && ingredient.SlotActualIndex != indexSlot)
            {
                ingredientsEnSlots[ingredient.SlotActualIndex] = null;
            }

            ingredientsEnSlots[indexSlot] = ingredient;
            ingredient.AssignarSlot(indexSlot, slotsDelPlat[indexSlot].position);

            ActualitzarBotoEmplatar();
        }

        public void TreureIngredientDelPlat(IngredientController ingredient)
        {
            if (ingredient.SlotActualIndex != -1)
            {
                ingredientsEnSlots[ingredient.SlotActualIndex] = null;
                ingredient.NetejarSlot();
                ingredientsAlPlatCount--;
                ActualitzarBotoEmplatar();
            }
        }

        public void Emplatar()
        {
            BloquejarIngredients();
            ActualitzarBotoEmplatar();

            // Opcional: Si vols retornar els ingredients a la taula quan es prem el botó
            for (int i = 0; i < ingredientsEnSlots.Length; i++)
            {
                if (ingredientsEnSlots[i] != null)
                {
                    ingredientsEnSlots[i].TornarAPosicioInicial();
                }
            }

            IngredientSO[] plat = new IngredientSO[ingredientsEnSlots.Length];

            for (int i = 0;i < ingredientsEnSlots.Length; i++)
            {
                plat[i] = ingredientsEnSlots[i].ingredient;
            }

            ingredientsEnSlots = new IngredientController[3];
            ingredientsAlPlatCount = 0;

            estrelles = ComprobarPlat(0, plat);
            if (estrelles < 2)
            {
                OnPlatEntregat?.Invoke();
                DesbloquejarIngredients();
                return;
            }

            botoEmplatar.SetActive(false);
            botoEntregar.SetActive(true);

            if (platFinal != null)
            {
                platFinal.GetComponent<Image>().sprite = nivellActual.platDemanat.Imatge;
                platFinal.SetActive(true);
            }
        }

        private int ComprobarPlat(int mode, IngredientSO[] platFet)
        {
            int estrelles = 0;

            if (mode == 0) // EXACTE: tots els ingredients tenen que ser iguals
            {
                IngredientSO[] ingredientsDemanats = nivellActual.platDemanat.Ingredients;

                for(int i = 0;i < ingredientsDemanats.Length;i++)
                    if (platFet.Contains(ingredientsDemanats[i]))
                        estrelles++;
            }

            return estrelles;
        }

        public void Entregar()
        {
            platFinal.SetActive(false);
            DesbloquejarIngredients();
            botoEmplatar.SetActive(true);
            ActualitzarBotoEmplatar();
            botoEntregar.SetActive(false);

            OnPlatEntregat?.Invoke();
        }

        public void BloquejarIngredients()
        {
            ingredientsBloquejats = true;
        }

        public void DesbloquejarIngredients()
        {
            ingredientsBloquejats = false;
        }

        private void ActualitzarBotoEmplatar()
        {
            if (botoEmplatar != null)
            {
                botoEmplatar.GetComponent<Button>().interactable = (ingredientsAlPlatCount == 3);
            }
        }
    }
}