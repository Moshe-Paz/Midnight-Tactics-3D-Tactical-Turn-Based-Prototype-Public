using UnityEngine;
using Unity.Cinemachine;

public class ScreenShake : MonoBehaviour
{
    private CinemachineImpulseSource cinemachineImpulseSource;
    public static ScreenShake Instance;


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }


    public void Shake(float intensity = 1f)
    {
         cinemachineImpulseSource.GenerateImpulse(intensity);
    }
}
