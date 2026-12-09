using UnityEngine;
using UnityEngine.SceneManagement;

public enum Emotion { Joy, Fear, Anger }

public class EmotionController : MonoBehaviour
{
    public Camera cam;
    public LayerMask interactMask;     // only the Interactable layer
    public LineRenderer beam;
    public float range = 15f;          // max distance from the DRONE to the target
    public float maxEnergy = 100f;
    public float pulseCost = 35f;
    public float regenPerSecond = 12f;

    public Emotion current = Emotion.Joy;
    public float energy;

    Color[] colors =
    {
        new Color(1.00f, 0.85f, 0.23f),   // Joy (Warm Yellow)
        new Color(0.61f, 0.32f, 0.88f),   // Fear (Purple)
        new Color(0.94f, 0.20f, 0.25f)    // Anger (Red)
    };
    float beamTimer;
    Vector3 beamEnd;

    EmotionObject lastPromptedTarget;
    float promptCheckTimer;

    void Start()
    {
        energy = maxEnergy;
        if (beam != null)
            beam.enabled = false;

        if (!IsEmotionUnlocked(current))
            current = Emotion.Joy;
    }

    public bool IsEmotionUnlocked(Emotion emotion)
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "Level1_Joy")
            return emotion == Emotion.Joy;
        if (sceneName == "Level2_Fear")
            return emotion == Emotion.Joy || emotion == Emotion.Fear;

        return true;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;      // ignore input while paused

        if (Input.GetKeyDown(KeyCode.Alpha1)) TrySelectEmotion(Emotion.Joy);
        if (Input.GetKeyDown(KeyCode.Alpha2)) TrySelectEmotion(Emotion.Fear);
        if (Input.GetKeyDown(KeyCode.Alpha3)) TrySelectEmotion(Emotion.Anger);

        energy = Mathf.Min(maxEnergy, energy + regenPerSecond * Time.deltaTime);

        if (Input.GetMouseButtonDown(0)) FirePulse();

        CheckNearbyEmotionPrompt();

        if (beamTimer > 0f && beam != null)    // show the beam for a short moment
        {
            beamTimer -= Time.deltaTime;
            beam.SetPosition(0, transform.position);
            beam.SetPosition(1, beamEnd);
        }
        if (beam != null)
            beam.enabled = beamTimer > 0f;
    }

    void TrySelectEmotion(Emotion targetEmotion)
    {
        if (!IsEmotionUnlocked(targetEmotion))
        {
            if (targetEmotion == Emotion.Fear)
                Say("FEAR IS NOT AVAILABLE YET!\nYou will unlock Fear in Level 2.");
            else if (targetEmotion == Emotion.Anger)
                Say("ANGER IS NOT AVAILABLE YET!\nYou will unlock Anger in Level 3.");
            return;
        }
        current = targetEmotion;
    }

    void CheckNearbyEmotionPrompt()
    {
        promptCheckTimer -= Time.deltaTime;
        if (promptCheckTimer > 0f) return;
        promptCheckTimer = 0.25f;

        if (lastPromptedTarget != null)
        {
            float distToLast = Vector3.Distance(transform.position, lastPromptedTarget.transform.position);
            if (distToLast > 12f)
                lastPromptedTarget = null;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, 9f, interactMask, QueryTriggerInteraction.Collide);
        EmotionObject nearest = null;
        float bestDist = float.MaxValue;

        foreach (Collider c in hits)
        {
            EmotionObject eo = c.GetComponentInParent<EmotionObject>();
            if (eo == null) continue;
            float d = Vector3.Distance(transform.position, eo.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                nearest = eo;
            }
        }

        if (nearest != null && nearest != lastPromptedTarget)
        {
            lastPromptedTarget = nearest;
            ShowRequiredEmotionHint(nearest.requiredEmotion);
        }
    }

    void ShowRequiredEmotionHint(Emotion required)
    {
        if (!IsEmotionUnlocked(required)) return;

        if (required == Emotion.Joy)
            Say("JOY REQUIRED!\nPress 1 to select Joy, then Left Click to activate the platform.");
        else if (required == Emotion.Fear)
            Say("FEAR REQUIRED!\nPress 2 to select Fear, then Left Click to reveal the hidden path.");
        else
            Say("ANGER REQUIRED!\nPress 3 to select Anger, then Left Click to break the barrier.");
    }

    void FirePulse()
    {
        if (!IsEmotionUnlocked(current))
        {
            current = Emotion.Joy;
            return;
        }

        // Ray from the center of the screen to find what the player aims at
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit[] hits = Physics.RaycastAll(ray, 100f, interactMask, QueryTriggerInteraction.Collide);
        if (hits == null || hits.Length == 0)
            return;                            // aimed at nothing

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        Vector3 playerPos = transform.position;
        RaycastHit? unactivatedInRange = null;
        RaycastHit? otherActiveInRange = null;
        RaycastHit? anyInRange = null;
        bool foundAnyEmotionObject = false;

        foreach (RaycastHit h in hits)
        {
            EmotionObject eo = h.collider.GetComponentInParent<EmotionObject>();
            if (eo == null) continue;
            foundAnyEmotionObject = true;

            if (Vector3.Distance(transform.position, h.point) > range)
                continue;

            if (!anyInRange.HasValue)
                anyInRange = h;

            bool isUnactivated = (eo.IsActiveNow == eo.startsVisible);
            if (isUnactivated)
            {
                if (!unactivatedInRange.HasValue)
                    unactivatedInRange = h;
            }
            else
            {
                bool standingOnThis =
                    Mathf.Abs(playerPos.x - eo.transform.position.x) <= 2.3f * Mathf.Max(1f, eo.transform.lossyScale.x) &&
                    Mathf.Abs(playerPos.z - eo.transform.position.z) <= 2.3f * Mathf.Max(1f, eo.transform.lossyScale.z) &&
                    playerPos.y >= eo.transform.position.y - 0.5f &&
                    playerPos.y <= eo.transform.position.y + 3.0f;

                if (!standingOnThis && !otherActiveInRange.HasValue)
                    otherActiveInRange = h;
            }
        }

        if (!foundAnyEmotionObject)
            return;

        RaycastHit? chosen = unactivatedInRange ?? otherActiveInRange ?? anyInRange;
        if (!chosen.HasValue)
        {
            Say("YOU ARE TOO FAR AWAY!\nMove closer to the object.");
            return;
        }

        if (energy < pulseCost)
        {
            Say("NOT ENOUGH ENERGY!\nWait for your energy to recharge.");
            return;
        }

        RaycastHit hit = chosen.Value;
        EmotionObject target = hit.collider.GetComponentInParent<EmotionObject>();
        if (target == null) return;

        energy -= pulseCost;
        if (beam != null)
        {
            beam.startColor = colors[(int)current];
            beam.endColor = colors[(int)current];
        }
        beamEnd = hit.point;
        beamTimer = 0.25f;

        if (!target.Activate(current))
        {
            int keyNum = (int)target.requiredEmotion + 1;
            string reqUpper = target.requiredEmotion.ToString().ToUpper();
            Say("WRONG EMOTION!\nSelect " + reqUpper + " by pressing " + keyNum + ".");
        }
    }

    void Say(string message)
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowHint(message);
        else
            Debug.Log(message);
    }
}
