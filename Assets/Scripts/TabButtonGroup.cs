using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;
using DG.Tweening; // Using DOTween for smooth highlighting

public class TabButtonGroup : MonoBehaviour
{
    [System.Serializable]
    public class TabButton
    {
        public Button button;
        public UnityEvent onClickEvent;
        [HideInInspector] public Image image;
    }

    public List<TabButton> tabButtons;

    [Header("Highlight Settings")]
    public Color activeColor = Color.white;
    public Color inactiveColor = new Color(0.7f, 0.7f, 0.7f, 1f);
    public float scaleMultiplier = 1.1f;
    public float transitionTime = 0.2f;

    void Start()
    {
        foreach (var tab in tabButtons)
        {
            tab.image = tab.button.GetComponent<Image>();

            // Add listener dynamically
            tab.button.onClick.AddListener(() => SelectButton(tab));

            // Set initial visual state
            ResetButtonVisual(tab);
        }

        // Optional: Select the first button by default
        if (tabButtons.Count > 0) SelectButton(tabButtons[0]);
    }

    public void SelectButton(TabButton selectedTab)
    {
        foreach (var tab in tabButtons)
        {
            if (tab == selectedTab)
            {
                // Highlight Effect
                tab.image.DOColor(activeColor, transitionTime);
                tab.button.transform.DOScale(Vector3.one * scaleMultiplier, transitionTime);

                // Invoke the specific event
                tab.onClickEvent?.Invoke();
            }
            else
            {
                ResetButtonVisual(tab);
            }
        }
    }

    private void ResetButtonVisual(TabButton tab)
    {
        tab.image.DOColor(inactiveColor, transitionTime);
        tab.button.transform.DOScale(Vector3.one, transitionTime);
    }
}