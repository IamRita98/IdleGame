using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public enum PlayerState
{
    idle,
    walking,
    skilling,
    combat
}

public class PlayerMovement : MonoBehaviour
{
    NavMeshAgent agent;
    //Animator animator;
    //float lookRotationSpeed = 8f;

    IdleSkilling idleSkilling;
    float minimumDistance = 1.5f;
    Vector3 targetPos;
    Rigidbody rb;
    public bool checkForArrival = false;
    public bool playerWantsToSkill = false;
    GameObject skillToWalkTowards;
    float extraSpaceLeftBetweenSkillAndPlayer = 2.5f;
    PlayerItemManager playerItemManager;

    public PlayerState currentState;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        //animator = GetComponent<Animator>();
        
        idleSkilling = GetComponent<IdleSkilling>();
        rb = GetComponent<Rigidbody>();
        playerItemManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<PlayerItemManager>();
    }

    private void OnEnable()
    {
        MouseRayCastManager.PlayerWantsToMove += MovePlayer;
        MouseRayCastManager.PlayerWantsToSkill += MoveToSkill;
        CheckForSkillCollision.OnSkillCollision += SkillCollision;
    }
    private void OnDisable()
    {
        MouseRayCastManager.PlayerWantsToMove -= MovePlayer;
        MouseRayCastManager.PlayerWantsToSkill -= MoveToSkill;
        CheckForSkillCollision.OnSkillCollision -= SkillCollision;
    }

    private void Update()
    {
        Controls();
        if (!checkForArrival) return;
        currentState = PlayerState.walking;
/*        if(skillToWalkTowards != null)
        {
            if (Vector3.Distance(transform.position, skillToWalkTowards.transform.position) <= minimumDistance + extraSpaceLeftBetweenSkillAndPlayer) //Prob change this to be a raycast at feet to check when they arrive then Stop()
            {
                idleSkilling.DetermineSkillingType(skillToWalkTowards);
                StopPlayer();
            }
        }
        else if (Vector3.Distance(transform.position, targetPos) <= minimumDistance) StopPlayer();*/
    }

    void SkillCollision(CapsuleCollider skillCollider)
    {
        if (!playerWantsToSkill) return;
        StopPlayer();
        idleSkilling.DetermineSkillingType(skillToWalkTowards);
        skillCollider.enabled = false;
    }

    void Controls()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            ShowInventory();
        }
    }

    void ShowInventory()
    {
        foreach (Item item in playerItemManager.inventory)
        {
            print(item.itemName);
        }
    }

    void MovePlayer(Vector3 targetPosition)
    {
        agent.destination = targetPosition;
        checkForArrival = true;
    }

    void StopPlayer()
    {
        if (currentState != PlayerState.skilling) currentState = PlayerState.idle;
        //skillToWalkTowards = null;
        checkForArrival = false;
        agent.destination = transform.position;
        rb.velocity = Vector3.zero;
    }

    void MoveToSkill(GameObject goClicked, Vector3 clickPos)
    {
        playerWantsToSkill = true;
        skillToWalkTowards = goClicked;
        if (Vector3.Distance(transform.position, goClicked.transform.position) > minimumDistance) MovePlayer(clickPos);
    }
}
