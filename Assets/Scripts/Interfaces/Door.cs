using System;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    public static event EventHandler<int> OnFirstTimeDoorOpen;
    private static readonly int IsOpenHash = Animator.StringToHash("IsOpen");
    private GridPosition gridPosition;
    private GridPosition gridPositionOffset;
    [SerializeField] private bool isOpen;
    [SerializeField] private int areaIndex;
    [SerializeField] private Vector3 positionOffset;
    [SerializeField] private Transform[] doorLights;
    [SerializeField] private Material doorLightMaterialRed;
    [SerializeField] private Material doorLightMaterialGreen;
    private Animator animator;
    private Action onInteractComplete;
    private float timer;
    private bool isActive;
    private bool firstTimeOpened;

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
        if(positionOffset != Vector3.zero)
        {
            gridPositionOffset = LevelGrid.Instance.GetGridPosition(positionOffset);
            LevelGrid.Instance.SetInteractableAtGridPosition(gridPositionOffset,this);
        }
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
        SetLights(isOpen);
        Pathfinding.Instance.SetIsWalkableGridPosition(gridPosition,isOpen);
        if(gridPositionOffset != null)
        {
            Pathfinding.Instance.SetIsWalkableGridPosition(gridPositionOffset,isOpen);            
        }
        animator.SetBool(IsOpenHash, isOpen);
        if (!firstTimeOpened && areaIndex >= 0)
        {
            firstTimeOpened = true;
            OnFirstTimeDoorOpen(this, areaIndex); 
        }
    }
    private void CloseDoor()
    {
        isOpen = false;
        SetLights(isOpen);
        Pathfinding.Instance.SetIsWalkableGridPosition(gridPosition,isOpen);
        if(gridPositionOffset != null)
        {
            Pathfinding.Instance.SetIsWalkableGridPosition(gridPositionOffset,isOpen);            
        }
        animator.SetBool(IsOpenHash, isOpen);
    }

    private void SetLights(bool isOpen)
    {
        foreach (Transform lightTransform in doorLights)
        {
            MeshRenderer meshRenderer = lightTransform.GetComponent<MeshRenderer>();
            if (isOpen)
            {
                meshRenderer.material = doorLightMaterialGreen;
            }
            else
            {
                meshRenderer.material = doorLightMaterialRed;
            }
        }
    }
}
