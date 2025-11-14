using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private GameObject diamondPrefab;
    [SerializeField] private GameObject comboPrefab;

    private GameObject currentDiamond;
    private GameObject player;
    private GameObject comboEffect;
    [SerializeField] private GameObject comboTextPrefab; // Add this

    private void Start()
    {
        player = GameObject.Find("Player");

        // Randomly spawn a diamond (1 in 5 chance)
        if (Random.Range(0, 5) == 0 && diamondPrefab != null)
        {
             currentDiamond = Instantiate(diamondPrefab);
            currentDiamond.transform.position = transform.position + diamondPrefab.transform.position;
        }

        // Create combo effect (disabled by default)
        if (comboPrefab != null)
        {
            comboEffect = Instantiate(comboPrefab, transform);
            comboEffect.SetActive(false);
        }
    }

    private void Update()
    {
        if (!player) return;

        // Destroy block if far behind the player
        float distanceBehind = player.transform.position.z - transform.position.z;
        if (distanceBehind > 30f)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.instance != null)
            GameManager.instance.updateComboAnimation -= UpdateComboAnimation;
        // No need to manually destroy currentDiamond — it’s a child and will auto-destroy
    }

    public void SubscribeToMethod()
    {
        if (GameManager.instance == null) return;

        // Ensure no duplicate subscriptions
        GameManager.instance.updateComboAnimation -= UpdateComboAnimation;
        GameManager.instance.updateComboAnimation += UpdateComboAnimation;
    }

    private void UpdateComboAnimation(bool isCombo)
    {
        if (comboEffect != null)
            comboEffect.SetActive(isCombo);

        if (isCombo && comboTextPrefab != null)
        {
            // Create floating text above the block
            GameObject comboText = Instantiate(comboTextPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);

            // Optional: make the text face the camera
            comboText.transform.LookAt(Camera.main.transform);
            comboText.transform.Rotate(0, 180f, 0); // Correct rotation if needed

            // Destroy after 1 second
            Destroy(comboText, 1f);
        }
    }

}
