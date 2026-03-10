using System;
using UnityEngine;
using Zenject;

public class GameSceneInstaller : MonoInstaller {
    [SerializeField] Game _game;
    [SerializeField] GameUI _gameUI;
    [SerializeField] Player _playerPrefab;

    [Header("Arguments")]
    [SerializeField] RoomConstructConfig _roomConfig;
    
    public override void InstallBindings() {
        MapConfig mapConfig = new MapConfig() { mapSize = new(6, 6) };
        
        Container.Bind<Map>().FromNew().AsSingle().WithArguments(mapConfig, _roomConfig);
        Container.BindInterfacesAndSelfTo<RoomGenerator>().FromNew().AsSingle().WithArguments(_roomConfig);
        Container.Bind<Player>().FromComponentInNewPrefab(_playerPrefab).AsSingle();
        Container.BindInterfacesAndSelfTo<Game>().FromInstance(_game).AsSingle();
        Container.BindInterfacesAndSelfTo<GameUI>().FromInstance(_gameUI).AsSingle();
        Container.BindInterfacesAndSelfTo<MapGenerator>().FromNew().AsSingle().WithArguments(mapConfig);
        
        Container.Bind<Interactor>().FromNew().AsSingle();
    }
}