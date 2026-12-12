using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;

    public TowerDataSO selectedTower;

    private Node hoveredNode;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (Time.timeScale == 0f || (GameManager.instance != null && GameManager.instance.gameEnded))
        {
            ClearHover();
            return;
        }

        if (Pointer.current == null || Camera.main == null)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            ClearHover();
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Node node = hit.collider.GetComponent<Node>();
            if (node != null)
            {
                if (hoveredNode != node)
                {
                    ClearHover();
                    hoveredNode = node;
                    hoveredNode.SetHover(true);
                }

                if (Pointer.current.press.wasPressedThisFrame)
                {
                    BuildTowerOn(node);
                }

                return;
            }
        }

        ClearHover();
    }

    public void SelectTower(TowerDataSO tower)
    {
        selectedTower = tower;
    }

    public bool CanBuild()
    {
        if (selectedTower == null || selectedTower.prefab == null || PlayerStats.instance == null)
        {
            return false;
        }

        return PlayerStats.instance.coins >= selectedTower.cost;
    }

    public void BuildTowerOn(Node node)
    {
        if (node.HasTower || !CanBuild())
        {
            return;
        }

        if (!PlayerStats.instance.SpendCoins(selectedTower.cost))
        {
            return;
        }

        node.PlaceTower(selectedTower);
    }

    void ClearHover()
    {
        if (hoveredNode != null)
        {
            hoveredNode.SetHover(false);
            hoveredNode = null;
        }
    }
}
