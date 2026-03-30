namespace Project.CardCollection
{
    public class DustButton : GameButton
    {
        public void SetEnable(int count)
        {
            currentButton.interactable = count > 0;
        }
    }
}