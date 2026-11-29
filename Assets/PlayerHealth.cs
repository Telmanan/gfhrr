using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float invulnerabilityTime = 1f; // чтобы HP не слетали за кадр
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private float fallDeathY = -15f;       // смерть при падении в пропасть

    private int currentHealth;
    private float lastHitTime = -999f;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    private void Update()
    {
        if (transform.position.y < fallDeathY)
            Restart();
    }

    public void TakeDamage(int amount)
    {
        if (Time.time < lastHitTime + invulnerabilityTime) return;

        lastHitTime = Time.time;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        UpdateUI();

        if (currentHealth <= 0)
            Restart();
    }

    private void UpdateUI()
    {
        if (healthText != null)
            healthText.text = "HP: " + currentHealth;
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}