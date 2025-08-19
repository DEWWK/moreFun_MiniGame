using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AbilityUIManager : MonoBehaviour
{
    public GameObject abilityPanel; // 预制体
    public Transform panelParent;         // 用于实例化Panel的父物体（比如Canvas下的一个空物体）

    private void OnEnable()
    {
       
        EventManager.OnPowerPelletEaten += (duration) => ShowAbilityUI("Power Pellet", AbilityColors.PowerPellet, duration);
        EventManager.OnLaserEaten += (duration) => ShowAbilityUI("Laser", AbilityColors.Laser, duration);
        EventManager.OnBeamEaten += (duration) => ShowAbilityUI("Beam", AbilityColors.Beam, duration);
        EventManager.OnFireEaten += (duration) => ShowAbilityUI("Fire", AbilityColors.Fire, duration);
        EventManager.OnGiantEaten += (duration) => ShowAbilityUI("Giant", AbilityColors.Giant, duration);
        EventManager.OnChildEaten += (duration) => ShowAbilityUI("Child", AbilityColors.Child, duration);
        EventManager.OnElectricEaten += (duration) => ShowAbilityUI("Electric", AbilityColors.Electric, duration);
        EventManager.OnBombEaten += (duration) => ShowAbilityUI("Bomb", AbilityColors.Bomb, duration);
        EventManager.OnTornadoEaten += (duration) => ShowAbilityUI("Tornado", AbilityColors.Tornado, duration);

    }

    private void OnDisable()
    {
        EventManager.OnPowerPelletEaten -= (duration) => ShowAbilityUI("Power Pellet", AbilityColors.PowerPellet, duration);
        EventManager.OnLaserEaten -= (duration) => ShowAbilityUI("Laser", AbilityColors.Laser, duration);
        EventManager.OnBeamEaten -= (duration) => ShowAbilityUI("Beam", AbilityColors.Beam, duration);
        EventManager.OnFireEaten -= (duration) => ShowAbilityUI("Fire", AbilityColors.Fire, duration);
        EventManager.OnGiantEaten -= (duration) => ShowAbilityUI("Giant", AbilityColors.Giant, duration);
        EventManager.OnChildEaten -= (duration) => ShowAbilityUI("Child", AbilityColors.Child, duration);
        EventManager.OnElectricEaten -= (duration) => ShowAbilityUI("Electric", AbilityColors.Electric, duration);
        EventManager.OnBombEaten -= (duration) => ShowAbilityUI("Bomb", AbilityColors.Bomb, duration);
        EventManager.OnTornadoEaten -= (duration) => ShowAbilityUI("Tornado", AbilityColors.Tornado, duration);

    }

    void ShowAbilityUI(string abilityName, string hexColor, float duration)
    {
        Color color = Color.white;
        if (!ColorUtility.TryParseHtmlString(hexColor, out color))
        {
            Debug.LogWarning($"Invalid color code: {hexColor}, using white instead.");
        }
        GameObject panelObj = Instantiate(abilityPanel, panelParent);
        AbilityPanel panel = panelObj.GetComponent<AbilityPanel>();
        panel.Setup(abilityName, color, duration);
    }
}