using System.Collections;
using Zenject;

public interface IOnEnterRoom {
    public IEnumerator OnEnter(Room room);
}
public class EndGameCall : Interaction, IOnEnterRoom {
    [Inject] GameUI _gameUI;
    [Inject] Player _player;
    
    public IEnumerator OnEnter(Room room) {
        if (!room.model.Is<TagEndRoom>()) yield break;
        
        _player.SetMovementActive(false);
        _gameUI.ShowFullscreenMessage("Ну вот и всё.\nЕсли кто-то сюда дошел, дайте знать, по возможности.");
        
        yield break;
    }
}