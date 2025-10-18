using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class AgentController : Agent
{
    [SerializeField] private Transform target;

    // UI flash settings
    [SerializeField] private Image screenOverlay;     // Fullscreen UI Image (Raycast Target off)
    [SerializeField] private float flashDuration = 0.08f; // Quelques centièmes de secondes
    [SerializeField] private float flashMaxAlpha = 0.4f;

    private Coroutine flashRoutine;

    public override void OnEpisodeBegin()
    {
        transform.localPosition = new Vector3(0f, 0.5f, 0f);

        int rand = Random.Range(0, 2);
        if (rand == 0)
        {
            target.localPosition = new Vector3(4f, 0.5f, 0f);
        }
        else
        {
            target.localPosition = new Vector3(-4f, 0.5f, 0f);
        }

        if (screenOverlay != null)
        {
            screenOverlay.enabled = false;
            var c = screenOverlay.color;
            c.a = 0f;
            screenOverlay.color = c;
        }
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(target.localPosition);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float move = actions.ContinuousActions[0];
        float moveSpeed = 2f;

        transform.localPosition += new Vector3(move, 0f) * Time.deltaTime * moveSpeed;
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var continuousActionsOut = actionsOut.ContinuousActions;
#if ENABLE_INPUT_SYSTEM
        float h = 0f;
        // Use Gamepad left stick when available
        if (Gamepad.current != null)
        {
            h = Gamepad.current.leftStick.x.ReadValue();
        }
        // Fallback to keyboard keys (A/D or arrows)
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h = -1f;
            else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h = 1f;
        }
        continuousActionsOut[0] = h;
#else
        continuousActionsOut[0] = Input.GetAxis("Horizontal");
#endif
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pellet"))
        {
            AddReward(10f);
            TriggerFlash(Color.green);
            EndEpisode();
        }
        else if (other.CompareTag("Wall"))
        {
            AddReward(-5f);
            TriggerFlash(Color.red);
            EndEpisode();
        }
    }

    private void TriggerFlash(Color baseColor)
    {
        if (screenOverlay == null) return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine(baseColor));
    }

    private System.Collections.IEnumerator FlashRoutine(Color baseColor)
    {
        screenOverlay.enabled = true;

        Color c = baseColor;
        c.a = flashMaxAlpha;
        screenOverlay.color = c;

        float t = 0f;
        while (t < flashDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(flashMaxAlpha, 0f, t / flashDuration);
            c.a = a;
            screenOverlay.color = c;
            yield return null;
        }

        screenOverlay.enabled = false;
        flashRoutine = null;
    }
}
