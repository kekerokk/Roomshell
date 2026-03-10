using Zenject;
public class ProjectInstaller : MonoInstaller {
    public override void InstallBindings() {
        CMS.Init();
    }

    void OnDestroy() {
        CMS.Unload();
    }
}
