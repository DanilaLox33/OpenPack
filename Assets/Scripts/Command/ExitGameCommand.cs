using UnityEngine;

namespace Project.UI
{
    public class ExitGameCommand : ICommand
    {
        public void Execute()
        {
            Application.Quit();
        }
    }
}