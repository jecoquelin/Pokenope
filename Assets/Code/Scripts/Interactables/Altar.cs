using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(FollowPlayerAround))]
public class Altar : Interactable
{
    private FollowPlayerAround followScript;

    [Header("Pierre de vie")]
    public GameObject lifeRock;

    [Header("Main du player")]
    public GameObject playerHand;

    [Header("Stand de la pierre de vie")]
    public GameObject lifeRockStand;

    void Start()
    {
        followScript = GetComponent<FollowPlayerAround>();
    }

    public override void Interact(Entity entity)
    {
        bool rockIsInHand = (lifeRock.transform.parent == playerHand.transform);
        bool rockIsOnThisAltar = (lifeRock.transform.parent == lifeRockStand.transform);

        if (rockIsOnThisAltar)
        {
            // La pierre est sur CE même autel → on la récupère
            PickUpRock();
        }
        else if (rockIsInHand)
        {
            // La pierre est dans la main du joueur → on la pose sur CET autel
            PlaceRockBack();
        }
        else
        {
            // La pierre est ailleurs → on ne peut rien faire
            Debug.Log("La pierre n'est pas ici et le joueur ne l'a pas.");
        }

        // UpdateFollowState();
    }

    public void PickUpRock()
    // TODO au premier pick up c'est pas animé
    {
        StopAllCoroutines();

        Vector3 handOffset = new(0, -0.1f, 0.25f);

        StartCoroutine(MoveRockTo(playerHand.transform, handOffset, 0.3f, () =>
        {
            Debug.Log("Pierre récupérée !");
        }));
    }

    public void PlaceRockBack()
    {
        StopAllCoroutines();

        StartCoroutine(MoveRockTo(lifeRockStand.transform, Vector3.zero, 0.3f, () =>
        {
            Debug.Log("Pierre reposée sur cet autel !");
        }));
    }

    private void UpdateFollowState()
    {
        bool rockIsOnThisAltar = (lifeRock.transform.parent == lifeRockStand.transform);
        bool rockIsInHand = (lifeRock.transform.parent == playerHand.transform);

        // Le script follow doit être actif uniquement quand la pierre est sur cet autel
        bool shouldEnable = rockIsOnThisAltar || rockIsInHand;

        followScript.enabled = shouldEnable;
        followScript.objectToShow.SetActive(shouldEnable);
    }

    public override void OnEnterArea(Entity entity)
    {
        UpdateFollowState();
    }

    private IEnumerator MoveRockTo(Transform target, Vector3 offset, float duration, Action onComplete = null)
    {
        lifeRock.transform.GetPositionAndRotation(out Vector3 startPos, out Quaternion startRot);
        Vector3 endPos = target.TransformPoint(offset);
        Quaternion endRot = target.rotation;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Clamp01(t / duration);

            lifeRock.transform.SetPositionAndRotation(Vector3.Lerp(startPos, endPos, lerp), Quaternion.Slerp(startRot, endRot, lerp));
            yield return null;
        }

        // À la fin → on fixe le parent
        lifeRock.transform.SetParent(target);
        lifeRock.transform.SetLocalPositionAndRotation(offset, Quaternion.identity);
        onComplete?.Invoke();

        UpdateFollowState();
    }

}


