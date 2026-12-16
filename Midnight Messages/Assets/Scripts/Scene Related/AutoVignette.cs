using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AutoVignette : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Volume globalVolume;
    [SerializeField] private ExhaustionMeter exhaustionMeter;

    [Header("Auto-Adjust Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float targetIntensity = 0.4f;
    [SerializeField] private float adjustSpeed = 2f;
    [SerializeField] private bool pulseEffect = false;
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float minPulseIntensity = 0.2f;

    private Vignette _vignette;

    private void Start()
    {
        // grab volume
        if (globalVolume == null)
        {
            Debug.Log("No Volume Found");
            globalVolume = GetComponent<Volume>();
        }

        // get vignette
        if (globalVolume != null && globalVolume.profile.TryGet(out _vignette))
        {
            Debug.Log("Vignette found");
            _vignette.intensity.overrideState = true;
            if(_vignette.intensity.overrideState)
            {
                Debug.Log("Overridden!");
            }
        }
        else
        {
            Debug.LogWarning("vignette not found");
        }
    }

    private void Update()
    {
        if (_vignette == null) return;
        targetIntensity = Mathf.Clamp01(exhaustionMeter.getStatus() / 10f);
        //Debug.Log(exhaustionMeter.getStatus());

        if (pulseEffect)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            _vignette.intensity.value = Mathf.Lerp(minPulseIntensity, targetIntensity, t);
        }
        else
        {
            _vignette.intensity.value = Mathf.Lerp(
                _vignette.intensity.value, 
                targetIntensity, 
                Time.deltaTime * adjustSpeed
            );
        }
    }

    public void SetTargetIntensity(float newIntensity)
    {
        targetIntensity = Mathf.Clamp01(newIntensity);
    }
}
