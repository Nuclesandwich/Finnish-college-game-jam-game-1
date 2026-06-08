using UnityEngine;

public class BlackholeGrow : MonoBehaviour
{
    [Header("Growth Settings")]
    public float growDuration = 5f;     // How long it takes to reach max size
    public float targetScale = 5f;      // The final scale size
    public AnimationCurve growthCurve;  // Optional for smoother growth

    private Vector3 startScale;
    private float timer = 0f;

    void Start()
    {
        startScale = transform.localScale;

        // If no growth curve is set, make it linear by default
        if (growthCurve == null || growthCurve.length == 0)
        {
            growthCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / growDuration);

        // Use the curve to smoothly interpolate the size
        float scaleMultiplier = Mathf.Lerp(1f, targetScale / startScale.x, growthCurve.Evaluate(t));
        transform.localScale = startScale * scaleMultiplier;

        // (Optional) destroy the black hole after growth finishes
        if (t >= 1f)
        {
            // Uncomment if you want it to disappear:
            // Destroy(gameObject, 2f);
        }
    }
}