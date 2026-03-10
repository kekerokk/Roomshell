using UnityEngine;

public class CoreSeeker : MonoBehaviour {
    [SerializeField] bool haveCore;

    public Core core { get; private set; }
    
    void Update() => haveCore = core;
    
    void OnTriggerEnter2D(Collider2D other) {
        if (!other.gameObject.TryGetComponent(out Core Core)) return;

        core = Core;
        core.SetBacklight(true);
    }
    void OnTriggerExit2D(Collider2D other) {
        if (!other.gameObject.TryGetComponent(out Core Core)) return;

        core.SetBacklight(false);
        core = null;
    }
}
