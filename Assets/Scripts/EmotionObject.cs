using System.Collections;
using UnityEngine;

public class EmotionObject : MonoBehaviour
{
    public Emotion requiredEmotion;
    public bool startsVisible = false;   // false: platform or bridge. true: barrier
    public float revertAfter = 6f;       // seconds. 0 = permanent
    public Collider solid;               // the REAL collider (on the Solid child)
    public Transform visual;             // the mesh child

    Vector3 fullScale;
    bool shown;
    Coroutine routine;

    void Start()
    {
        fullScale = visual.localScale;
        shown = startsVisible;
        solid.enabled = shown;
        visual.localScale = shown ? fullScale : Vector3.zero;
    }

    void Update()
    {
        // grow or shrink smoothly (looks like it materializes)
        Vector3 goal = shown ? fullScale : Vector3.zero;
        visual.localScale = Vector3.MoveTowards(visual.localScale, goal, fullScale.magnitude * 4f * Time.deltaTime);
    }

    // Returns false if the player used the wrong emotion
    public bool Activate(Emotion used)
    {
        if (used != requiredEmotion) return false;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Run());
        return true;
    }

    IEnumerator Run()
    {
        SetShown(!startsVisible);
        if (revertAfter > 0f)
        {
            yield return new WaitForSeconds(revertAfter);
            SetShown(startsVisible);
        }
    }

    void SetShown(bool value)
    {
        shown = value;
        solid.enabled = value;
    }
}