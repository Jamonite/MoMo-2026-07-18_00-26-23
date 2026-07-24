using Zenject;

public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<InputService>().AsSingle();
        Container.Bind<PlayerInputController>().AsSingle();
        Container.Bind<Player>().FromComponentInHierarchy().AsSingle();
    }
}