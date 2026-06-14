using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ScreenShake : MonoBehaviour
{
    [Header("震动参数")]
    [SerializeField] private float shakeDuration = 0.15f;  // 震动持续时间
    [SerializeField] private float shakeMagnitude = 0.3f;   // 震动强度

    private Vector3 originalPosition;
    private float currentShakeTime = 0f;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    void Update()
    {
        if (currentShakeTime > 0)
        {
            // 产生随机偏移
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;
            transform.localPosition = originalPosition + new Vector3(x, y, 0);

            currentShakeTime -= Time.unscaledDeltaTime;
        }
        else
        {
            // 震动结束，恢复原位
            transform.localPosition = originalPosition;
        }
    }

    // 外部调用的震动函数
    public void Shake()
    {
        currentShakeTime = shakeDuration;
    }

    // 可以自定义强度和时长的版本
    public void Shake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
        currentShakeTime = duration;
    }
}
