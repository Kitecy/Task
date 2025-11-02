namespace Task
{
    public class MusicSwitchButton : VolumeButton
    {
        private void Start()
        {
            InvokeClickedEvent(Controller.MusicEnabled);
        }

        protected override void OnClick()
        {
            if (Controller.MusicEnabled)
                Controller.SetOffMusic();
            else
                Controller.SetOnMusic();

            InvokeClickedEvent(Controller.MusicEnabled);
        }
    }
}
