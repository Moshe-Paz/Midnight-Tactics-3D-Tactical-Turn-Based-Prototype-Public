using System;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    private static readonly int IsOpenHash = Animator.StringToHash("IsOpen");
    private GridPosition gridPosition;
    [SerializeField] private bool isOpen;
    private Animator animator;
    private Action onInteractComplete;
    private float timer;
    private bool isActive;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(!isActive) return;

        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            isActive = false;
            onInteractComplete();
        }
        
    }



    void Start()
    {
        Setup();
    }

    private void Setup()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.SetInteractableAtGridPosition(gridPosition,this);
        if (isOpen)
        {
            OpenDoor();
        }
        else
        {
            CloseDoor();
        }
    }
    public void Interact(Action onInteractComplete)
    {
        this.onInteractComplete = onInteractComplete;
        isActive = true;
        timer = 1.1f;
        if (isOpen)
        {
            CloseDoor();
        }
        else
        {
            OpenDoor();
        }

    }

    private void OpenDoor()
    {
        isOpen = true;
        Pathfinding.Instance.SetIsWalkableGridPosition(gridPosition,isOpen);
        animator.SetBool(IsOpenHash, isOpen);
    }
    private void CloseDoor()
    {
        isOpen = false;
        Pathfinding.Instance.SetIsWalkableGridPosition(gridPosition,isOpen);
        animator.SetBool(IsOpenHash, isOpen);
    }

}
