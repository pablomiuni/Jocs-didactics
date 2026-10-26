using UnityEngine;

namespace UnDiaAlBosc
{
    [RequireComponent(typeof(Collider2D))]
    public class DishSlot : MonoBehaviour
    {
        public bool estaOcupat = false;
        public GameObject ingredientActual;

        private void OnTriggerStay2D(Collider2D other)
        {
            // Només comprovem si l'objecte és un ingredient
            IngredientController ingredient = other.GetComponent<IngredientController>();

            // Si hi ha un ingredient, el jugador NO l'està arrossegant (l'ha soltat) i el lloc està lliure
            if (ingredient != null && !ingredient.estaSentArrossegat && !estaOcupat)
            {
                CollocarIngredient(ingredient);
            }
        }

        private void CollocarIngredient(IngredientController ingredient)
        {
            estaOcupat = true;
            ingredientActual = ingredient.gameObject;

            // Movem l'ingredient exactament al centre d'aquest lloc
            ingredient.transform.position = transform.position;

            // Avisem a l'ingredient de quin és el seu lloc actual
            ingredient.AssignarLloc(this);
        }

        public void BuidarLloc()
        {
            estaOcupat = false;
            ingredientActual = null;
        }
    }
}