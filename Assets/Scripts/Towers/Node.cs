using UnityEngine;

public class Node : MonoBehaviour
{
    public Color hoverColor = Color.gray;
    public Vector3 positionOffset = new Vector3(0f, 0.5f, 0f);

    private Renderer rend;
    private Color startColor;
    private GameObject tower;

    public bool HasTower => tower != null;

    void Start()
    {
        rend = GetComponent<Renderer>();
        startColor = rend.material.color;
    }

    public void SetHover(bool isHovered)
    {
        if (rend == null)
        {
            return;
        }

        if (isHovered && !HasTower)
        {
            rend.material.color = hoverColor;
        }
        else
        {
            rend.material.color = startColor;
        }
    }

    public void PlaceTower(TowerDataSO towerData)
    {
        if (HasTower || towerData == null || towerData.prefab == null)
        {
            return;
        }

        tower = Instantiate(towerData.prefab, transform.position + positionOffset, Quaternion.identity);

        Crossbow crossbow = tower.GetComponentInChildren<Crossbow>();
        if (crossbow != null && crossbow.towerData == null)
        {
            crossbow.towerData = towerData;
        }

        Cannon cannon = tower.GetComponentInChildren<Cannon>();
        if (cannon != null && cannon.towerData == null)
        {
            cannon.towerData = towerData;
        }

        Turret turret = tower.GetComponentInChildren<Turret>();
        if (turret != null && turret.towerData == null)
        {
            turret.towerData = towerData;
        }

        SetHover(false);
    }
}
