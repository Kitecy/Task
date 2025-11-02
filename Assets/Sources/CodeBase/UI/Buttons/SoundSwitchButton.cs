namespace Task
{
    public class SoundSwitchButton : VolumeButton
    {
        private void Start()
        {
            InvokeClickedEvent(Controller.SoundEnabled);
        }

        protected override void OnClick()
        {
            if (Controller.SoundEnabled)
                Controller.SetOffSounds();
            else
                Controller.SetOnSounds();

            InvokeClickedEvent(Controller.SoundEnabled);
        }
    }
}
