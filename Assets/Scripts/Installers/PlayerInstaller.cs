using UnityEngine;
using Zenject;

public class PlayerInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<Player>().FromComponentOnRoot().AsSingle();

        Container.Bind<PlayerVisual>().FromComponentInChildren().AsSingle();
    }
}