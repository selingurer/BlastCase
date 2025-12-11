using Service;

namespace UI
{
    using Event;
    using VContainer;
    using UnityEngine;
    using UnityEngine.UI;

    public class LevelCompletedPanel : BasePanel
    {
        [SerializeField] private TMPro.TMP_Text levelCompletedText;
        [SerializeField] private Button _btnCompletedLevel;

        private IEventMap _eventMap;
        private IPoolService _poolService;

        [Inject]
        public void Construct(IEventMap eventMap, IPoolService poolService)
        {
            _eventMap = eventMap;
            _poolService = poolService;
        }

        protected override void Register()
        {
            base.Register();
            _btnCompletedLevel.onClick.AddListener(OnBtnClickedCompletedPanel);
        }

        protected override void UnRegister()
        {
            base.UnRegister();
            _btnCompletedLevel.onClick.RemoveListener(OnBtnClickedCompletedPanel);
        }

        private void OnBtnClickedCompletedPanel()
        {
            _eventMap.Publish(new LevelCompletedClicked());
            _poolService.ReturnPanel(this);
        }
    }
}