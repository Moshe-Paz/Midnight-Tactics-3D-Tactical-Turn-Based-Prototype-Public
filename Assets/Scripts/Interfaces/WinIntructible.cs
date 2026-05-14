using System;
using UnityEngine;

public class WinIntructible : MonoBehaviour,IInteractable
{
    public static event EventHandler OnAnyClick;
    [SerializeField] private Transform lightTransform;
    [SerializeField] private Material redLight;
    [SerializeField] private Material greenLight;
    private GridPosition gridPosition;
    private Action onInteractComplete;
    private float timer;
    private bool isActive;
    private bool isClicked = false;


    void Start()
    {
        Setup();
    }

    void Update()
    {
        if(!isActive) return;

        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            isActive = false;
            onInteractComplete();
            OnAnyClick?.Invoke(this, EventArgs.Empty);
        }
        
    }

    private void Setup()
    {
        gridPosition = LevelGrid.Instance.GetGridPosition(transform.position);
        LevelGrid.Instance.SetInteractableAtGridPosition(gridPosition,this);
        SetLights(isClicked);

    }
    public void Interact(Action onInteractionComplete)
    {
        this.onInteractComplete = onInteractionComplete;
        isActive = true;
        isClicked = true;
        SetLights(isClicked);
        timer = 0.5f;
    }

    private void SetLights(bool isClicked)
    {
        MeshRenderer meshRenderer = lightTransform.GetComponent<MeshRenderer>();
        if (isClicked)
        {
            meshRenderer.material = greenLight;
        }
        else
        {
            meshRenderer.material = redLight;
        } 
    }
}
