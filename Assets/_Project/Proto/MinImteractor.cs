using UnityEngine;

public class MinImteractor : MonoBehaviour
{
    
    public void Select()
    {
        print("Selected");
    }

    public void Deselect()
    {
        print("Deselected");
    }

    public void Interact()
    {
        Destroy(gameObject);
    }
}
