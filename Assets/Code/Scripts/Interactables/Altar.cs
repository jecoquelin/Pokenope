using System;
using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(FollowPlayerAround))]
public class Altar : Interactable
{
    private FollowPlayerAround followScript;
    private GameObject lifeRockStand;

    [Header("Pierre de vie")]
    public GameObject lifeRock;

    [Header("Main du player")]
    public GameObject playerHand;

    [Header("Autel de fin du jeu")]
    public Boolean endOfGame;

    public GameOver gameOverManager;

    void Start()
    {
        followScript = GetComponent<FollowPlayerAround>();

        if (lifeRockStand == null)
        {
            GameObject found = transform.Find("LifeRockStand").gameObject;
            if (found != null) {
                lifeRockStand = found;
            } else {
                Debug.LogWarning("LifeRockStand introuvable !");
            }
        }
    }

    public override void Interact(Entity entity)
    {
        bool rockIsInHand = (lifeRock.transform.parent == playerHand.transform);
        bool rockIsOnThisAltar = (lifeRock.transform.parent == lifeRockStand.transform);

        if (rockIsOnThisAltar)
        {
            PickUpRock();
            SetFollowText("X");
        }
        else if (rockIsInHand)
        {
            PlaceRockBack();
            SetFollowText("X");
        }
        else
        {
            Debug.Log("La pierre n'est pas ici et le joueur ne l'a pas.");
            SetFollowText("La pierre de vie est requise.");
        }
    }

    public void PickUpRock()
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
            if (endOfGame) {
                // TODO lancer la fin du jeu
                gameOverManager.ShowGameOver("Bravo vous avez sauvé tous les Pokémon\n\nMerci d'avoir joué !", true);
            }
        }));
    }

    private void UpdateFollowState()
    {
        bool rockIsOnThisAltar = (lifeRock.transform.parent == lifeRockStand.transform);
        bool rockIsInHand = (lifeRock.transform.parent == playerHand.transform);
        bool shouldEnable = rockIsOnThisAltar || rockIsInHand;

        if (shouldEnable)
        {
            SetFollowText("X");
        }
        // permet de desactiver le suivi du tooltip au besoin 
        // followScript.enabled = shouldEnable;
        // followScript.objectToShow.SetActive(shouldEnable);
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

        lifeRock.transform.SetParent(target);
        lifeRock.transform.SetLocalPositionAndRotation(offset, Quaternion.identity);
        onComplete?.Invoke();

        UpdateFollowState();
    }

    public void SetFollowText(string newText)
    {
        // D'abord TMP
        TextMeshPro tmp = followScript.objectToShow.GetComponentInChildren<TextMeshPro>(true);
        if (tmp != null)
        {
            tmp.text = newText;
            return;
        }

        Debug.LogWarning("Aucun Text ou TextMeshProUGUI trouvé dans objectToShow.");
    }
}

