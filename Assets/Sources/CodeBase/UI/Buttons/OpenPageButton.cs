using UnityEngine;

namespace Task
{
    public class OpenPageButton : ActionButton
    {
        [SerializeField] private GameObject _page;

        protected override void OnClick()
        {
            _page.SetActive(true);
        }
    }
}
