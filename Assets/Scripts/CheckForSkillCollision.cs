using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckForSkillCollision : MonoBehaviour
{
    CapsuleCollider thisCollider;
    public static event Action<CapsuleCollider> OnSkillCollision;


    private void Start()
    {
        thisCollider = GetComponent<CapsuleCollider>();
        thisCollider.enabled = false;
    }
    private void OnEnable()
    {
        MouseRayCastManager.PlayerWantsToSkill += EnableCollider;
        MouseRayCastManager.PlayerWantsToMove += DisableCollider;
    }
    private void OnDisable()
    {
        MouseRayCastManager.PlayerWantsToSkill -= EnableCollider;
        MouseRayCastManager.PlayerWantsToMove -= DisableCollider;
    }

    public void EnableCollider(GameObject skillClicked, Vector3 pos)
    {
        thisCollider.enabled = true;
    }
    public void DisableCollider(Vector3 pos)
    {
        thisCollider.enabled = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != Constants.instance.SKILLLAYER) return;
        OnSkillCollision?.Invoke(thisCollider);
    }
}
