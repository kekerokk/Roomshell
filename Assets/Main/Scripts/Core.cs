using UnityEngine;

public class Core : MonoBehaviour {
    [field: SerializeField] public Rigidbody2D rb {get;private set;}
    [field: SerializeField] public Collider2D col {get;private set;}
    [SerializeField] SpriteRenderer _backlight;

    public void SetBacklight(bool val) => _backlight.gameObject.SetActive(val);
}
