using System.Collections.Generic;
using UnityEngine;

namespace Task
{
    public class StorageView : MonoBehaviour
    {
        [SerializeField] private Storage _storage;

        [Header("Cards settings")]
        [SerializeField] private Transform _cardsContainer;
        [SerializeField] private ResourceCard _cardPrefab;

        private List<ResourceCard> _cards = new();

        private void OnEnable()
        {
            UpdateCards();
        }

        private void Start()
        {
            IReadOnlyDictionary<Resource, float> resources = _storage.CountsOfResources;

            foreach (KeyValuePair<Resource, float> pair in resources)
                CreateCard(pair.Key, pair.Value);
        }

        private void CreateCard(Resource resource, float count)
        {
            ResourceCard card = Instantiate(_cardPrefab, _cardsContainer);
            card.Initialize(resource, count);

            _cards.Add(card);
        }

        private void UpdateCards()
        {
            foreach (ResourceCard card in _cards)
                card.UpdateCount(_storage.CountsOfResources[card.Resource]);
        }
    }
}
