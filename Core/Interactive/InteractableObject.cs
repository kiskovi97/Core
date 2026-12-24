using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Kiskovi.Core
{
    public class InteractableObject : MonoBehaviour
    {
        private HashSet<GameObject> players = new HashSet<GameObject>();
        private HashSet<InteractionObject> interactions = new HashSet<InteractionObject>();

        public GameObject nearObject;
        public GameObject nearestObject;
        public GameObject notNearEnoughObject;

        [SerializeField]
        private ActionList _onTriggerEnterActions = new();

        [SerializeField]
        private ActionList _onTriggerExitActions = new();

        public GameObject ClosestObject => interactions.FirstOrDefault()?.gameObject;

        [Inject]
        private void InjectActions(DiContainer container)
        {
            _onTriggerEnterActions.Inject(container);
            _onTriggerExitActions.Inject(container);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player") && other.isTrigger == false)
            {
                players.Add(other.gameObject);
                _onTriggerEnterActions.Execute();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.CompareTag("Player") && other.isTrigger == false)
            {
                players.Remove(other.gameObject);
                if (players.Count == 0)
                    _onTriggerExitActions.Execute();
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && collision.isTrigger == false)
            {
                players.Add(collision.gameObject);
                _onTriggerEnterActions.Execute();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Player") && other.isTrigger == false)
            {
                players.Remove(other.gameObject);
                _onTriggerExitActions.Execute();
            }
        }

        protected void Awake()
        {
            players.Clear();
            interactions.Clear();

            if (nearObject != null)
                nearObject.SetActive(false);
            if (notNearEnoughObject != null)
                notNearEnoughObject.SetActive(true);
            if (nearestObject != null)
                nearestObject.SetActive(false);
        }

        private void OnDisable()
        {
            players.Clear();
            interactions.Clear();

            if (nearObject != null)
                nearObject.SetActive(false);
            if (notNearEnoughObject != null)
                notNearEnoughObject.SetActive(true);
            if (nearestObject != null)
                nearestObject.SetActive(false);
        }

        private void Update()
        {
            if (nearObject != null)
                nearObject.SetActive(players.Any());
            if (notNearEnoughObject != null)
                notNearEnoughObject.SetActive(!players.Any());
            if (nearestObject != null)
                nearestObject.SetActive(interactions.Any());
        }

        internal void AddNearest(InteractionObject interactionObject)
        {
            interactions.Add(interactionObject);
        }

        internal void RemoveNearest(InteractionObject interactionObject)
        {
            interactions.Remove(interactionObject);
        }
    }
}
