using UnityEngine;

public class CrusherController : MonoBehaviour
{
    public enum CrusherState
    {
        OpenHold,
        Closing,
        ClosedHold,
        Opening
    }

    [Header("Blocks")]
    public Transform leftBlock;
    public Transform rightBlock;

    [Header("Movement Settings")]
    [Tooltip("Axis along which Left moves toward Right (e.g. (0, 0, 1) for Z axis).")]
    public Vector3 moveAxis = Vector3.forward;
    public float moveDistance = 1.6f;
    public float moveSpeed = 4f;
    public float closedDuration = 0.6f;
    public float openDuration = 1.8f;

    Vector3 leftOpenPos;
    Vector3 rightOpenPos;
    Vector3 leftClosedPos;
    Vector3 rightClosedPos;

    CrusherState state = CrusherState.OpenHold;
    float stateTimer;

    void Start()
    {
        if (leftBlock == null || rightBlock == null) return;

        Vector3 dir = moveAxis.sqrMagnitude > 0.0001f ? moveAxis.normalized : Vector3.forward;
        leftOpenPos = leftBlock.localPosition;
        rightOpenPos = rightBlock.localPosition;
        leftClosedPos = leftOpenPos + dir * moveDistance;
        rightClosedPos = rightOpenPos - dir * moveDistance;

        state = CrusherState.OpenHold;
        stateTimer = 0f;
        ApplyPositions(0f);
    }

    void Update()
    {
        if (leftBlock == null || rightBlock == null) return;

        float travelTime = moveSpeed > 0.01f ? moveDistance / moveSpeed : 0.01f;
        stateTimer += Time.deltaTime;

        switch (state)
        {
            case CrusherState.OpenHold:
                ApplyPositions(0f);
                if (stateTimer >= openDuration)
                {
                    state = CrusherState.Closing;
                    stateTimer = 0f;
                }
                break;

            case CrusherState.Closing:
            {
                float t = Mathf.Clamp01(stateTimer / travelTime);
                ApplyPositions(Mathf.SmoothStep(0f, 1f, t));
                if (t >= 1f)
                {
                    state = CrusherState.ClosedHold;
                    stateTimer = 0f;
                }
                break;
            }

            case CrusherState.ClosedHold:
                ApplyPositions(1f);
                if (stateTimer >= closedDuration)
                {
                    state = CrusherState.Opening;
                    stateTimer = 0f;
                }
                break;

            case CrusherState.Opening:
            {
                float t = Mathf.Clamp01(stateTimer / travelTime);
                ApplyPositions(Mathf.SmoothStep(1f, 0f, t));
                if (t >= 1f)
                {
                    state = CrusherState.OpenHold;
                    stateTimer = 0f;
                }
                break;
            }
        }
    }

    void ApplyPositions(float closedFactor)
    {
        leftBlock.localPosition = Vector3.Lerp(leftOpenPos, leftClosedPos, closedFactor);
        rightBlock.localPosition = Vector3.Lerp(rightOpenPos, rightClosedPos, closedFactor);
    }
}
