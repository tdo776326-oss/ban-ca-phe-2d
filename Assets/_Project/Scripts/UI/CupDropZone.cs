using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RainyCafe.UI
{
    /// <summary>
    /// Vùng thả nguyên liệu trên chiếc cốc pha chế.
    /// </summary>
    public class CupDropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private BrewingStationUI station;
        [SerializeField] private Image highlightRing;

        private Coroutine _bounceRoutine;

        public void Bind(BrewingStationUI owner, Image ring = null)
        {
            station = owner;
            if (ring != null) highlightRing = ring;
            SetHighlight(false);
        }

        public void OnDrop(PointerEventData eventData)
        {
            SetHighlight(false);
            if (eventData == null || eventData.pointerDrag == null || station == null)
                return;

            var dragItem = eventData.pointerDrag.GetComponent<IngredientDragItem>();
            if (dragItem != null && dragItem.Ingredient != null)
            {
                if (station.TryAddIngredientFromUI(dragItem.Ingredient))
                {
                    PlayBounce();
                }
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData != null && eventData.pointerDrag != null &&
                eventData.pointerDrag.GetComponent<IngredientDragItem>() != null)
            {
                SetHighlight(true);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetHighlight(false);
        }

        public void PlayBounce()
        {
            if (!gameObject.activeInHierarchy) return;
            if (_bounceRoutine != null) StopCoroutine(_bounceRoutine);
            _bounceRoutine = StartCoroutine(BounceRoutine());
        }

        private void SetHighlight(bool active)
        {
            if (highlightRing == null) return;
            Color c = highlightRing.color;
            c.a = active ? 0.55f : 0f;
            highlightRing.color = c;
        }

        private IEnumerator BounceRoutine()
        {
            float elapsed = 0f;
            const float duration = 0.22f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.1f;
                transform.localScale = Vector3.one * scale;
                yield return null;
            }
            transform.localScale = Vector3.one;
            _bounceRoutine = null;
        }
    }
}
