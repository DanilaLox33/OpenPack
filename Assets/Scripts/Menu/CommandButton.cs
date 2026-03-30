namespace Project.UI
{
    public abstract class CommandButton<TCommand> : GameButton where TCommand : ICommand
    {
        protected TCommand command;

        protected virtual void Awake()
        {
            InitCommand();
        }

        public abstract void InitCommand();

        protected override void ClickButton()
        {
            command.Execute();
            base.ClickButton();
        }
    }
}