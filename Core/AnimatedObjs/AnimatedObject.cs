using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Kiskovi.Core
{
    public class AnimatedObject : MonoBehaviour
    {
        [Header("Hide trigger: onHide")]
        [Header("Show trigger: onShow")]
        [Header("Destroy trigger: onDestroy")]
        [Space]
        [SerializeField]
        private float hideTime = 0.5f;

        [SerializeField]
        private float destroyTime = 0.5f;

        [SerializeField]
        private float debounceTime = 0.5f;

        [SerializeField]
        private List<Animator> animators = new List<Animator>();

        [SerializeField]
        private bool unscaledTime;

        public TriggerAction onHide;
        public TriggerAction onShow;

        private bool prevValue = false;
        private bool isDestroying = false;

        public bool PrevValue => prevValue;

        private void Awake()
        {
            prevValue = true;
        }

        protected void OnEnable()
        {
            if (onShow != null) onShow.Trigger();
        }

        public void SetActive(bool active, bool instant = false)
        {
            if (instant)
            {
                prevValue = active;
                gameObject.SetActive(active);
                return;
            }
            if (active)
            {
                StopAllCoroutines();
                gameObject.SetActive(true);
                SetTrigger("onShow");
            }
            else if (prevValue != active)
            {
                if (gameObject.activeInHierarchy)
                    StartCoroutine(SetActiveFalse());
                else
                    gameObject.SetActive(false);
            }
            prevValue = active;
        }

        public void Destroy()
        {
            if (isDestroying)
                return;
            isDestroying = true;

            StopAllCoroutines();
            StartCoroutine(DestroyAnimation());
        }

        private IEnumerator DestroyAnimation()
        {
            if (onHide != null) onHide.Trigger();
            SetTrigger("onDestroy");
            if (unscaledTime)
                yield return new WaitForSecondsRealtime(destroyTime);
            else
                yield return new WaitForSeconds(destroyTime);

            Destroy(gameObject);
        }

        private IEnumerator SetActiveFalse()
        {
            if (unscaledTime)
                yield return new WaitForSecondsRealtime(debounceTime);
            else
                yield return new WaitForSeconds(debounceTime);
            if (onHide != null) onHide.Trigger();
            SetTrigger("onHide");
            if (unscaledTime)
                yield return new WaitForSecondsRealtime(hideTime);
            else
                yield return new WaitForSeconds(hideTime);

            gameObject.SetActive(false);
        }

        private void SetTrigger(string trigger)
        {
            foreach (var animator in animators)
                if (animator != null && animator.gameObject.activeInHierarchy)
                {
                    if (animator.parameters.Any(item => item.name == trigger))
                        animator.SetTrigger(trigger);
                    if (
                        trigger != "onDestroy"
                        && animator.parameters.Any(item => item.name == "onDestroy")
                    )
                        animator.ResetTrigger("onDestroy");
                    if (
                        trigger != "onHide"
                        && animator.parameters.Any(item => item.name == "onHide")
                    )
                        animator.ResetTrigger("onHide");
                    if (
                        trigger != "onShow"
                        && animator.parameters.Any(item => item.name == "onShow")
                    )
                        animator.ResetTrigger("onShow");
                }
        }
    }
}
