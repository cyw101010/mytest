using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DragonPlus.Localization
{
    public abstract class AbstractLocalize : MonoBehaviour
    {
        [SerializeField] protected string Term;

        protected string CurrLocalize = string.Empty;

        protected abstract void Localize();

        private void OnEnable()
        {
            if (NeedChangeLocalize())
                Localize();

            //LocalizationManager.OnLocalization += Localize;
        }

        //private void OnDisable()
        //{
        //    //LocalizationManager.OnLocalization -= Localize;
        //}

        //private void OnDestroy()
        //{
        //    //LocalizationManager.OnLocalization -= Localize;
        //}

        private void Start()
        {
            Localize();
        }

        public void SetTerm(string term)
        {
            this.Term = term;
            Localize();
        }

        public string GetTerm()
        {
            return this.Term;
        }

        private bool NeedChangeLocalize()
        {
            return CurrLocalize != LocalizationManager.Instance.GetCurrentLocale();
        }
    }
}