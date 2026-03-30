using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

[CreateAssetMenu(fileName = "InputInstaller", menuName = "Installers/InputInstaller")]
public class InputInstaller : ScriptableObjectInstaller<InputInstaller>
{
    [SerializeField] private InputActionAsset inputActions;

    public override void InstallBindings()
    {
        Container.Bind<InputActionAsset>().FromInstance(inputActions).AsSingle();
        Container.Bind<GameInputSystem>().AsSingle();
        Container.Bind<IGameInput>().To<UIGameInput>().AsSingle();
    }
}