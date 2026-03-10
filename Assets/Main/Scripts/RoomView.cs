using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class RoomView : MonoBehaviour {
    [SerializeField] List<Transform> _spritesContainers = new();
    [SerializeField] Image _signPrefab, _directionArrow;

    Vector2 size => ((RectTransform)transform).rect.size;

    [Button]
    public void AddRoomSign(Sprite sprite) {
        foreach (Transform container in _spritesContainers) {
            Instantiate(_signPrefab, container).sprite = sprite;
        }
    }

    public void Show(bool value) {
        foreach (Transform container in _spritesContainers) {
            container.gameObject.SetActive(value);
        }
    }
    public void AddDirectionView(Vector2Int side, Vector2Int direction) {
        foreach (Transform container in _spritesContainers) {
            var arrow = Instantiate(_directionArrow, container);
            arrow.gameObject.SetActive(true);
            // arrow.rectTransform.localPosition = size / 4f * side;
            arrow.rectTransform.localRotation = Quaternion.LookRotation(Vector3.forward, -direction.ToVector3());
        }
    }
}
