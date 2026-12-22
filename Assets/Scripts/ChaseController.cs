using UnityEngine;

public class ChaseController : MonoBehaviour
{
    [SerializeField] private Transform agnesTransform;
    [SerializeField] private SpriteRenderer agnesRenderer;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform[] ambushGrates;
    [SerializeField] private DialogueManager dialogueManager;
    [SerializeField] private UIController uiController;
    [SerializeField] private float chaseSpeed = 2.65f;
    [SerializeField] private float catchDistance = 0.65f;
    [SerializeField] private float startDelay = 1.4f;

    [SerializeField] private Transform[] route;
    private Transform[] openings;
    private int waypoint;
    private bool active;
    private bool hidden;
    private float timer;
    private float delay;
    private System.Action onCatch;

    private void Awake()
    {
        openings = new Transform[ambushGrates.Length];
        for (int i = 0; i < ambushGrates.Length; i++)
            openings[i] = ambushGrates[i].GetComponentInChildren<SpriteRenderer>(true).transform;
    }

    public void StartChase(Vector3 spawnPos, System.Action catchCallback)
    {
        delay = startDelay;
        waypoint = 0;
        agnesTransform.position = spawnPos;
        agnesTransform.gameObject.SetActive(true);
        hidden = false;
        timer = 2.8f;
        onCatch = catchCallback;
        active = true;
    }

    public void StopChase()
    {
        active = false;
        hidden = false;
        agnesTransform.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!active || dialogueManager.IsActive || GameManager.GameplayPaused)
        {
            return;
        }

        if (delay > 0f)
        {
            delay -= Time.deltaTime;
            return;
        }
        timer -= Time.deltaTime;

        if (hidden)
        {
            if (timer <= 0f)
            {
                EmergeFromGrate();
            }
            return;
        }

        float dist = Vector2.Distance(playerTransform.position, agnesTransform.position);

        if (dist <= catchDistance)
        {
            active = false;
            agnesTransform.gameObject.SetActive(false);
            onCatch?.Invoke();
            return;
        }

        if (timer <= 0f)
        {
            hidden = true;
            agnesTransform.gameObject.SetActive(false);
            timer = 1.0f;
            return;
        }

        int target = NearestTile(playerTransform.position);
        if (agnesTransform.position == route[waypoint].position && waypoint != target)
            waypoint += target > waypoint ? 1 : -1;

        Vector3 goal = target == waypoint ? playerTransform.position : route[waypoint].position;
        if (Mathf.Abs(goal.x - agnesTransform.position.x) > 0.05f)
            agnesRenderer.flipX = goal.x > agnesTransform.position.x;

        agnesTransform.position = Vector3.MoveTowards(agnesTransform.position, goal, chaseSpeed * Time.deltaTime);
    }

    private int NearestTile(Vector3 position)
    {
        int best = 0;
        float nearest = (route[0].position - position).sqrMagnitude;
        for (int i = 1; i < route.Length; i++)
        {
            float distance = (route[i].position - position).sqrMagnitude;
            if (distance >= nearest) continue;
            nearest = distance;
            best = i;
        }
        return best;
    }

    private void EmergeFromGrate()
    {
        int target = NearestTile(playerTransform.position);
        int best = -1;
        Transform opening = null;
        for (int i = 0; i < ambushGrates.Length; i++)
        {
            Transform grate = ambushGrates[i];
            int tile = NearestTile(grate.position);
            if (tile > best && tile <= target - 2 && Vector2.Distance(grate.position, playerTransform.position) > 2f)
            {
                best = tile;
                opening = openings[i];
            }
        }
        if (best >= 0)
        {
            waypoint = best;
            agnesTransform.position = opening.position;
        }
        agnesTransform.gameObject.SetActive(true);
        hidden = false;
        timer = Random.Range(2.6f, 3.4f);

        if (AudioController.Instance != null)
            AudioController.Instance.PlaySfx(AudioController.Instance.sfxVentOpen, 0.9f);

        uiController.TriggerFlicker(0.25f);
    }
}
