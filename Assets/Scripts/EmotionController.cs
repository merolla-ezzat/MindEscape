using UnityEngine;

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

    [Header("Audio")]
    public AudioSource pulseAudio;
    public AudioClip pulseClip;

    public Emotion current = Emotion.Joy;
    public float energy;

    Color[] colors =
    {
        new Color(0.18f, 0.90f, 0.84f),   // Joy
        new Color(1.00f, 0.72f, 0.01f),   // Fear
        new Color(1.00f, 0.18f, 0.58f)    // Anger
    };
    float beamTimer;
    Vector3 beamEnd;

    void Start()
    {
        energy = maxEnergy;
        beam.enabled = false;

        if (pulseAudio == null)
            pulseAudio = GetComponent<AudioSource>();
        if (pulseAudio == null)
            pulseAudio = gameObject.AddComponent<AudioSource>();

        pulseAudio.spatialBlend = 0f;
        pulseAudio.playOnAwake = false;

        TrailRenderer trail = GetComponent<TrailRenderer>();
        if (trail == null)
        {
            trail = gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.4f;
            trail.startWidth = 0.14f;
            trail.endWidth = 0f;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.45f, 0f), new GradientAlphaKey(0f, 1f) }
            );
            trail.colorGradient = g;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;      // ignore input while paused

        if (Input.GetKeyDown(KeyCode.Alpha1)) current = Emotion.Joy;
        if (Input.GetKeyDown(KeyCode.Alpha2)) current = Emotion.Fear;
        if (Input.GetKeyDown(KeyCode.Alpha3)) current = Emotion.Anger;

        energy = Mathf.Min(maxEnergy, energy + regenPerSecond * Time.deltaTime);

        if (Input.GetMouseButtonDown(0)) FirePulse();

        if (beamTimer > 0f)                    // show the beam for a short moment
        {
            beamTimer -= Time.deltaTime;
            beam.SetPosition(0, transform.position);
            beam.SetPosition(1, beamEnd);
        }
        beam.enabled = beamTimer > 0f;
    }

    void FirePulse()
    {
        // Ray from the center of the screen to find what the player aims at
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f, interactMask, QueryTriggerInteraction.Collide))
            return;                            // aimed at nothing

        if (Vector3.Distance(transform.position, hit.point) > range)
        {
            Say("Too far away. Move closer!");
            return;
        }
        if (energy < pulseCost)
        {
            Say("Not enough energy.");
            return;
        }

        EmotionObject target = hit.collider.GetComponentInParent<EmotionObject>();
        if (target == null) return;

        energy -= pulseCost;
        if (pulseAudio != null)
        {
            if (pulseClip != null)
                pulseAudio.PlayOneShot(pulseClip);
            else if (pulseAudio.clip != null)
                pulseAudio.PlayOneShot(pulseAudio.clip);
        }

        beam.startColor = colors[(int)current];
        beam.endColor = colors[(int)current];
        beamEnd = hit.point;
        beamTimer = 0.25f;

        if (!target.Activate(current))
            Say("Wrong emotion! This needs " + target.requiredEmotion + ".");
    }

    void Say(string message)
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowHint(message);
        else
            Debug.Log(message);
    }
}