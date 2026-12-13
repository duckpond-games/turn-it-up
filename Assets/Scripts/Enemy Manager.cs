using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    [SerializeField] Material mat;

    List<EnemyHealth> enemies;

    [SerializeField] GameObject onWin;
    [SerializeField] TMP_Text winText;

    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;

        enemies = new();
    }

    public void RegisterEnemy(EnemyHealth enemy)
    {
        enemies.Add(enemy);
        mat.SetFloat("_Remaining", enemies.Count);
    }

    public void DeregisterEnemy(EnemyHealth enemy)
    {
        enemies.Remove(enemy);
        mat.SetFloat("_Remaining", enemies.Count);

        if (enemies.Count == 0)
        {
            onWin.SetActive(true);
            winText.text = FindFirstObjectByType<SpeedrunTimer>().GetText();
        }
    }
}
