using UnityEngine;
using UnityEngine.UI;

public class ObstacleWindowManager : MonoBehaviour
{
    public static ObstacleWindowManager Instance;

    public Button useShovelButton;
    public Button useHpButton;
    public Button cancelButton;

    private Obstacle currentObstacle;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            useShovelButton.onClick.AddListener(OnUseShovel);
            useHpButton.onClick.AddListener(OnUseHP);
            cancelButton.onClick.AddListener(Hide);
            gameObject.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Show(Obstacle obstacle, bool hasShovel, bool canAffordHP)
    {
        currentObstacle = obstacle;
        useShovelButton.gameObject.SetActive(hasShovel);
        useHpButton.gameObject.SetActive(canAffordHP);
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        currentObstacle = null;
        gameObject.SetActive(false);
    }

    private void OnUseShovel() => currentObstacle?.DestroyWithShovel();
    private void OnUseHP() => currentObstacle?.DestroyWithHP();
}