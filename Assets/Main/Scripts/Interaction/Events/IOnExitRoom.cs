using System.Collections;
using Zenject;

public interface IOnExitRoom {
    public IEnumerator OnExit(Room room);
}

public class ChangeGravityToPlayer : Interaction,IOnEnterRoom, IOnExitRoom {
    [Inject] Player _player;
    
    public IEnumerator OnExit(Room room) {
        if(!room.model.Is<TagZeroGravityRoom>()) yield break;
        
        _player.movement.SetMoveConfig(MoveConfig.@default);
        yield break;
    }
    public IEnumerator OnEnter(Room room) {
        if(!room.model.Is<TagZeroGravityRoom>()) yield break;
        
        _player.movement.SetMoveConfig(MoveConfig.ZeroGrav);
    }
}