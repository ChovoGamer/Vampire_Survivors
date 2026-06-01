using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Health playerHealth;
    public Image hpFill;

    public float maxWidth = 300f;

    void Update()
    {
        float hpPercent =
            (float)playerHealth.currentHp /
            playerHealth.maxHp;

        RectTransform rect =
            hpFill.GetComponent<RectTransform>();

        rect.sizeDelta = new Vector2(
            maxWidth * hpPercent,
            rect.sizeDelta.y
        );
    }
}