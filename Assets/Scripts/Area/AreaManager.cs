using UnityEngine;

public class AreaManager : MonoBehaviour
{
    public AreaInfo areaInfo;

    public void ShowAreaInfo(Area area)
    {
        areaInfo.SetInfo(area.Name, area.Subtitle);
        areaInfo.Show();
    }
}
