using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class FishingMinigame : MonoBehaviour, IPointerDownHandler
{
    public float circleLingerTime = 10;
    public float circleVerticalBuffer = 50;
    public float circleHorizontalBuffer = 50;
    RectTransform parentPanel;
    IdleSkilling idleSkilling;
    UIManager uiManager;

    private void Awake()
    {
        uiManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<UIManager>();
    }
    private void OnEnable()
    {
        idleSkilling = GameObject.FindGameObjectWithTag("Player").GetComponent<IdleSkilling>();
        parentPanel = transform.parent.GetComponent<RectTransform>();
        RandomizeCirclesSpotOnMinigameScreen();
    }

    private void OnPointerDown(PointerEventData eventData)
    {
        idleSkilling.wantToApplyMinigameBonus = true;
        uiManager.ApplyMinigameBonusVFX();
    }
    void RandomizeCirclesSpotOnMinigameScreen()
    {
        float panelWidth = 1640f;
        float panelHeight = 800f;
        float spawnPosX = Random.Range(0, panelWidth);
        float spawnPosY = Random.Range(0, panelHeight);
        ResetMinigameBonus();
        PlaceCircle(spawnPosX, spawnPosY);
    }

    void ResetMinigameBonus()
    {
        idleSkilling.wantToApplyMinigameBonus = false;
        uiManager.UnapplyMinigameBonusVFX();
    }

    void PlaceCircle(float spawnPosX, float spawnPosY)
    {
        transform.position = new Vector3(spawnPosX, spawnPosY, 0);
        StartCoroutine(CircleLingeringInPlace());
    }

    IEnumerator CircleLingeringInPlace()
    {
        yield return new WaitForSeconds(circleLingerTime);
        RandomizeCirclesSpotOnMinigameScreen();
    }

    void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
    {
        OnPointerDown(eventData);
    }
}
