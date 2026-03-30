using UnityEngine;

namespace Project.UI
{
    public class LoadSceneButton : CommandButton<LoadSceneCommand>
    {
        [SerializeField] private string _sceneName=string.Empty;
        public override void InitCommand()
        {
            command = new LoadSceneCommand(_sceneName);
        }
    }
}

