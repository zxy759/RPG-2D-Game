using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ExpManager : MonoBehaviour
{
    public int level;
    public int currentrExp;
    public int expToLevel = 10;
    public float expGrowthMultiplier = 1.2f;
    public TMP_Text currentLevelText ;
    public Slider expSlider;
    private void Start()
    {
        UpdateUI();
    }
    private void OnEnable()
    {
        EnemyHealth.OnMonsterDefeated += GainExperience;   
    }
    private void OnDisable()
    {
        EnemyHealth.OnMonsterDefeated -= GainExperience;
    }
    public void GainExperience(int amount)
    {
        currentrExp += amount;
        if (currentrExp >= expToLevel)
        {
            LevelUp();
        }
        UpdateUI();
    }
        private void LevelUp()
    {
        level++;
        currentrExp -= expToLevel;
        expToLevel=Mathf.RoundToInt(expToLevel * expGrowthMultiplier);

    }   
       public void UpdateUI()
    {
        // 防御：Inspector 里引用丢了也不至于整个系统崩掉
        if (expSlider != null)
        {
            expSlider.maxValue = expToLevel;
            expSlider.value = currentrExp;
        }
        if (currentLevelText != null)
        {
            currentLevelText.text = "Level: " + level;
        }
    }
       
  

}   

