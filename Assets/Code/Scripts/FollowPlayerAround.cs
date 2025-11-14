using TMPro;
using UnityEditor.Rendering;
using UnityEngine;

// Permet d'afficher un gameobject autour d'un object en fonction de la position d'une caméra
// il faut que l'object sur lequel est appliqué ce script possède un collider
public class FollowPlayerAround : MonoBehaviour
{
    [Header("L'object à afficher")]
    public GameObject objectToShow;

    private Transform cameraOfPlayer;

    [Header("Distance du centre l'object sur lequel le script est appliqué")]
    public float radius = 0.7f;

    [Header("Hauteur au-dessus de l'object sur lequel le script est appliqué")]
    public float height = 1f;

    [Header("Vitesse de suivi")]
    public float smoothSpeed = 1f;

    private bool _visible;
    private Transform _object;
    private Vector3 _velocity = Vector3.zero;

    void Awake()
    {
        SetGameObjectVisible(false, true);
        Debug.Log($"Awake called on {name}");
        _object = transform;
        if (!cameraOfPlayer)
        {
            cameraOfPlayer = Camera.main.transform;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled) return;
        if (other.CompareTag("Player"))
        {
            SetGameObjectVisible(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!isActiveAndEnabled) return;
        if (other.CompareTag("Player"))
        {
            SetGameObjectVisible(false);
        }
    }


    void Update()
    {
        if (_visible && cameraOfPlayer != null)
        {
            // direction joueur → game object
            Vector3 dir = cameraOfPlayer.position - _object.position;
            dir.y = 0f;
            dir.Normalize();

            // position cible autour du game object
            Vector3 targetPos = _object.position + dir * radius + Vector3.up * height;

            // déplacement fluide
            objectToShow.transform.position = Vector3.SmoothDamp(objectToShow.transform.position, targetPos, ref _velocity, 1f / smoothSpeed);

            // orientation vers le joueur
            objectToShow.transform.LookAt(cameraOfPlayer.position, Vector3.up);
            objectToShow.transform.Rotate(0f, 180f, 0f);
        }
    }

    void SetGameObjectVisible(bool v, bool force = false)
    {
        if (!force && _visible == v) return;
        _visible = v;
        objectToShow.SetActive(v);
    }
}
