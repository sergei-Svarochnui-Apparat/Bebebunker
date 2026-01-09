using UnityEngine;

public class BackpackObj : MonoBehaviour
{
    public PlayerBackpack PBackpack => _playerBackpack;
    public int Width => width;
    public int Height => height;
    
    private PlayerBackpack _playerBackpack;
    
    [SerializeField] private int width;
    [SerializeField] private int height;
    

    public void CreateBackpack()
    {
        _playerBackpack = new PlayerBackpack(width, height);
        _playerBackpack.Resize(width, height);
    }
    
}
