using System.Xml.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public PlayerClassSO startingClass;
    public PlayerStats playerStats;
    public WeaponController weaponController;
    public WeaponInventory playerInventory;
    public Canvas playerCanvas;
    public Canvas upgradeCanvas;
    public static GameManager Instance;
    private void Awake()
    {
        // Prevent duplicate GameManagers when returning to the first scene
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Keeps this object alive between scenes
        DontDestroyOnLoad(playerStats);
        DontDestroyOnLoad(startingClass);
        DontDestroyOnLoad(weaponController);
        DontDestroyOnLoad(playerInventory);
        DontDestroyOnLoad(playerCanvas);
        DontDestroyOnLoad(upgradeCanvas);


    }
    void Start()
    {
        playerStats.Initialize(startingClass);
        // Add the starting weapon to the player's inventory
        playerInventory.AddWeapon(startingClass.startingWeapon);
    }
}
