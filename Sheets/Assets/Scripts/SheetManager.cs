using TMPro;
using UnityEngine;

public class SheetManager : MonoBehaviour 
{
    public GameObject sheet;
    public GameObject pagePrefab;
    public GameObject activeTabPrefab;
    public GameObject inactiveTabPrefab;

    public string[] tabs;

    public void Start()         => Generate();

    [ContextMenu("Generate")]
    public void Generate()
    {
        foreach (Transform child in sheet.transform)
            DestroyImmediate(child.gameObject);

        int startX  = 5;
        int spacing = 15;
        for (int i = 0; i < 6; i++)
        {
            GameObject tab = Instantiate(inactiveTabPrefab);
            tab.transform.SetParent(sheet.transform, false);
            RectTransform rt = tab.GetComponent<RectTransform>();
            if (rt != null)
                rt.anchoredPosition = new Vector2(startX + i * spacing, 0);
            TextMeshProUGUI tmp = tab.GetComponentInChildren<TextMeshProUGUI>();
            tmp.text = tabs[i];
        }
    }
}