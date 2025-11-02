using UnityEngine;

namespace Task
{
    public class ClosePageButton : ActionButton
    {
        [SerializeField] private GameObject _page;

        protected override void OnClick()
        {
            _page.SetActive(false);
        }
    }
}
