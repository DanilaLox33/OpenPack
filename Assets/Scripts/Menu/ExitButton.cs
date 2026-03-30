namespace Project.UI
{
    public class ExitButton : CommandButton<ExitGameCommand>
    {
        public override void InitCommand()
        {
            command = new ExitGameCommand();
        }
    }
}

