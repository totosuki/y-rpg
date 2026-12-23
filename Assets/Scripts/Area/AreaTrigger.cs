using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] private Area area;

    private AreaManager areaManager;

    void Start()
    {
        areaManager = GetComponentInParent<AreaManager>();
    }
    
    public void ShowAreaInfo()
    {
        areaManager.ShowAreaInfo(area);
    }
}
