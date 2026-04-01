using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapController_Dynamic : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform mapParent;
    public GameObject areaPrefab;
    public RectTransform playerIcon;

    [Header("Colours")]
    public Color defaultColour = Color.gray; // areas on our map that we are not in
    public Color currentAreaColour = Color.green; // active area colour

    [Header("Map Settings")]
    public GameObject mapBounds; // parent of area colliders
    public PolygonCollider2D initialArea; // initial starting area
    public float mapScale = 10f; // adjust map size on UI

    private PolygonCollider2D[] mapAreas; // children of map bounds
    private Dictionary<string, RectTransform> uiAreas = new Dictionary<string, RectTransform>(); // map each PolygonCollider2D to corresponding RectTransform

    public static MapController_Dynamic Instance { get; set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        mapAreas = mapBounds.GetComponentsInChildren<PolygonCollider2D>();
    }

    // generate map
    public void GenerateMap(PolygonCollider2D newCurrentArea = null)
    {
        PolygonCollider2D currentArea = newCurrentArea != null ? newCurrentArea : initialArea;

        ClearMap();

        foreach (PolygonCollider2D area in mapAreas)
        {
            CreateAreaUI(area, area == currentArea);
        }

        MovePlayerIcon(currentArea.name);
    }

    // clear map
    private void ClearMap()
    {
        foreach (Transform child in mapParent)
        {
            Destroy(child.gameObject);
        }

        uiAreas.Clear();
    }

    private void CreateAreaUI(PolygonCollider2D area, bool isCurrent)
    {
        // instantiate prefab for image
        GameObject areaImage = Instantiate(areaPrefab, mapParent);
        RectTransform rectTransform = areaImage.GetComponent<RectTransform>();

        // get bounds
        Bounds bounds = area.bounds;

        // scale UI image fit map and bounds
        rectTransform.sizeDelta = new Vector2(bounds.size.x * mapScale, bounds.size.y * mapScale);
        rectTransform.anchoredPosition = bounds.center * mapScale;

        // set colour based on current or not
        areaImage.GetComponent<Image>().color = isCurrent ? currentAreaColour : defaultColour;

        // add to dictionary
        uiAreas[area.name] = rectTransform;
    }

    public void UpdateCurrentArea(string newCurrentArea)
    {
        // update colour
        foreach (KeyValuePair<string, RectTransform> area in uiAreas)
        {
            area.Value.GetComponent<Image>().color = area.Key == newCurrentArea ? currentAreaColour : defaultColour;
        }

        MovePlayerIcon(newCurrentArea);
    }

    private void MovePlayerIcon(string newCurrentArea)
    {
        if (uiAreas.TryGetValue(newCurrentArea, out RectTransform areaUI))
        {
            // if current area was found set the icon position to centre of area
            playerIcon.anchoredPosition = areaUI.anchoredPosition;
        }
    }
}
