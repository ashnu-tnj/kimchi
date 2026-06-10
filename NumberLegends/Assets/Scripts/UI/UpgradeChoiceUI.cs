using System.Collections.Generic;
using NumberLegends.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NumberLegends.UI
{
    /// <summary>
    /// Level-up screen showing three big, icon-first upgrade cards. One tap
    /// picks the upgrade and play resumes — no reading required (PDR §3).
    /// </summary>
    public class UpgradeChoiceUI : MonoBehaviour
    {
        [System.Serializable]
        public class Card
        {
            public Button button;
            public Image icon;
            public TMP_Text label;
        }

        [SerializeField] private UpgradeSystem upgradeSystem;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Card[] cards;

        private readonly List<UpgradeOption> shownOptions = new();

        private void OnEnable()
        {
            if (upgradeSystem != null)
                upgradeSystem.ChoicesOffered += ShowChoices;
        }

        private void OnDisable()
        {
            if (upgradeSystem != null)
                upgradeSystem.ChoicesOffered -= ShowChoices;
        }

        private void Start()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);

            for (int i = 0; i < cards.Length; i++)
            {
                int index = i;
                cards[i].button.onClick.AddListener(() => Pick(index));
            }
        }

        private void ShowChoices(IReadOnlyList<UpgradeOption> options)
        {
            shownOptions.Clear();
            shownOptions.AddRange(options);

            for (int i = 0; i < cards.Length; i++)
            {
                bool hasOption = i < options.Count;
                cards[i].button.gameObject.SetActive(hasOption);
                if (!hasOption)
                    continue;

                cards[i].icon.sprite = options[i].icon;
                cards[i].label.text = options[i].displayName;
            }

            if (panelRoot != null)
                panelRoot.SetActive(true);
        }

        private void Pick(int index)
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);

            if (index < shownOptions.Count)
                upgradeSystem.Choose(shownOptions[index]);
        }
    }
}
