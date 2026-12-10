using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;

    public TowerDataSO selectedTower;
    public int coins = 200;

    private Node hoveredNode;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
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
        return selectedTower != null && selectedTower.prefab != null && coins >= selectedTower.cost;
    }

    public void BuildTowerOn(Node node)
    {
        if (node.HasTower || !CanBuild())
        {
            return;
        }

        coins -= selectedTower.cost;
        node.PlaceTower(selectedTower.prefab);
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
