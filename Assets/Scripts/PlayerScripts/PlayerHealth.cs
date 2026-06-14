using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("低血量效果")]
    public Image lowHealthOverlay;  // 拖拽红色覆盖层
    public float maxAlpha = 0.5f;   // 最大透明度（0-1）
    public float smoothSpeed = 2f;   // 过渡速度


    public TMP_Text healthText;
    public Animator healthTextAnim;

    private void Start()
    {
        healthText.text = "HP: " + StatsManager.Instance.currentHealth + " / " + StatsManager.Instance.maxHealth;

        if (lowHealthOverlay != null)
        {
            Color color = lowHealthOverlay.color;
            color.a = 0;
            lowHealthOverlay.color = color;
        }
    }

    private void Update()
    {
        UpdateLowHealthEffect();
    }

    public void ChangeHealth(int amount)
    {
        StatsManager.Instance.currentHealth += amount;
        healthTextAnim.Play("TextUpdate");
        healthText.text = "HP: " + StatsManager.Instance.currentHealth + " / " + StatsManager.Instance.maxHealth;
        if (StatsManager.Instance.currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    private void UpdateLowHealthEffect()
    {
        if (lowHealthOverlay == null) return;

        // 计算血量百分比
        float healthPercent = (float)StatsManager.Instance.currentHealth / StatsManager.Instance.maxHealth;

        // 低于1/4时，血量越少红色越深
        float targetAlpha = 0f;
        if (healthPercent < 0.5f)
        {
            // 线性插值：血量0%时alpha最大，血量25%时alpha为0
            targetAlpha = maxAlpha * (1 - healthPercent / 0.5f);
        }

        // 平滑过渡
        Color color = lowHealthOverlay.color;
        color.a = Mathf.Lerp(color.a, targetAlpha, Time.deltaTime * smoothSpeed);
        lowHealthOverlay.color = color;
    }
}
