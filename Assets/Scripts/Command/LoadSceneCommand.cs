using UnityEngine.SceneManagement;

namespace Project.UI
{
    public class LoadSceneCommand : ICommand
    {
        private readonly string _sceneName;

        public LoadSceneCommand(string sceneName)
        {
            _sceneName = sceneName;
        }

        public void Execute()
        {
            SceneManager.LoadScene(_sceneName);
        }
    }
}