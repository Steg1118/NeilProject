using UnityEngine;
using System.Collections;

// Ambush predator: lurks behind a tree (tag "obstructDecor"), mostly hidden
// with a sliver of itself peeking out, until the player wanders within
// detectionRadius - then it drops the disguise and chases relentlessly.
// If the player manages to put loseInterestRadius between them, it doesn't
// just give up: it slips off to another nearby tree and goes back into
// hiding, ready to ambush again.
//
// Movement/state here fully replaces enemybehavior's own wander/chase
// (see enemybehavior.aiControlledExternally); onHit/death/bleed/expdrop
// still come from enemybehavior so this stays shootable via GunMovement.
public class TreeAmbushBehavior : MonoBehaviour
{
    public GameObject player;
    public float detectionRadius = 8f;
    public float loseInterestRadius = 25f;
    public float chaseSpeed = 7f;
    public float treeSearchRadius = 45f;
    public float minRelocateDistanceFromPlayer = 20f;
    public float peekOffset = 0.35f;
    public int hiddenSortingOrder = 1;
    public float relocateVanishDelay = 0.25f;
    public float relocateReappearDelay = 0.25f;

    enemybehavior enemyStats;
    SpriteRenderer sr;
    layerorder layerorderScript;
    Rigidbody2D rb;

    enum State { Hidden, Chasing, Relocating }
    State state = State.Hidden;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        enemyStats = GetComponent<enemybehavior>();
        sr = GetComponent<SpriteRenderer>();
        layerorderScript = GetComponent<layerorder>();
        rb = GetComponent<Rigidbody2D>();

        if (enemyStats != null)
        {
            enemyStats.aiControlledExternally = true;
        }

        HideBehindTree(FindHideTree(transform.position));
    }

    void Update()
    {
        if (player == null || IsDead())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float dist = Vector2.Distance(transform.position, player.transform.position);

        switch (state)
        {
            case State.Hidden:
                rb.linearVelocity = Vector2.zero;
                if (dist <= detectionRadius)
                {
                    EnterChasing();
                }
                break;

            case State.Chasing:
                Vector2 toPlayer = (player.transform.position - transform.position);
                rb.linearVelocity = toPlayer.normalized * chaseSpeed;
                if (dist >= loseInterestRadius)
                {
                    EnterRelocating();
                }
                break;

            case State.Relocating:
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    bool IsDead()
    {
        return enemyStats != null && enemyStats.health <= 0f;
    }

    void EnterChasing()
    {
        state = State.Chasing;
        if (layerorderScript != null)
        {
            layerorderScript.enabled = true;
        }
    }

    void EnterRelocating()
    {
        state = State.Relocating;
        rb.linearVelocity = Vector2.zero;
        StartCoroutine(RelocateRoutine());
    }

    IEnumerator RelocateRoutine()
    {
        if (sr != null)
        {
            sr.enabled = false;
        }

        yield return new WaitForSeconds(relocateVanishDelay);

        Transform tree = FindHideTree(player.transform.position);
        if (tree != null)
        {
            transform.position = HiddenPositionFor(tree);
        }
        else
        {
            // No tree found nearby - lurk out of sight rather than reappear on the player.
            Vector2 fallback = (Vector2)player.transform.position + Random.insideUnitCircle.normalized * minRelocateDistanceFromPlayer;
            transform.position = fallback;
        }

        yield return new WaitForSeconds(relocateReappearDelay);

        if (sr != null)
        {
            sr.enabled = true;
        }

        HideBehindTree(tree);
    }

    void HideBehindTree(Transform tree)
    {
        state = State.Hidden;

        if (tree != null)
        {
            transform.position = HiddenPositionFor(tree);
        }

        if (layerorderScript != null)
        {
            layerorderScript.enabled = false;
        }
        if (sr != null)
        {
            sr.sortingOrder = hiddenSortingOrder;
        }
    }

    Vector3 HiddenPositionFor(Transform tree)
    {
        Vector2 offset = Random.insideUnitCircle.normalized * peekOffset;
        return tree.position + new Vector3(offset.x, offset.y, 0f);
    }

    Transform FindHideTree(Vector3 searchOrigin)
    {
        GameObject[] trees = GameObject.FindGameObjectsWithTag("obstructDecor");
        Transform best = null;
        float bestDist = float.MaxValue;

        foreach (GameObject tree in trees)
        {
            if (tree == null)
            {
                continue;
            }

            float distFromPlayer = Vector2.Distance(tree.transform.position, player.transform.position);
            if (distFromPlayer < minRelocateDistanceFromPlayer)
            {
                continue;
            }

            float distFromOrigin = Vector2.Distance(tree.transform.position, searchOrigin);
            if (distFromOrigin > treeSearchRadius)
            {
                continue;
            }

            if (distFromOrigin < bestDist)
            {
                bestDist = distFromOrigin;
                best = tree.transform;
            }
        }

        return best;
    }
}
