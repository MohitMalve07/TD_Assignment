using UnityEngine;

public class Node : MonoBehaviour
{
    public Color hoverColor = Color.white;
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

    public void PlaceTower(GameObject towerPrefab)
    {
        if (HasTower || towerPrefab == null)
        {
            return;
        }

        tower = Instantiate(towerPrefab, transform.position + positionOffset, Quaternion.identity);
        SetHover(false);
    }
}
