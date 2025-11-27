using UnityEngine;

public class PebbleProjectile : Projectile
{
    [Header("Settings")]
    [SerializeField] private Transform variantsContainer;

    protected override void Awake()
    {
        SelectRandomVariant();
        base.Awake();
    }

    private void SelectRandomVariant()
    {
        if (variantsContainer == null || variantsContainer.childCount == 0) return;

        var selectedIndex = Random.Range(0, variantsContainer.childCount);

        for (var i = 0; i < variantsContainer.childCount; i++)
        {
            // Activates only the selected index, disables others
            variantsContainer.GetChild(i).gameObject.SetActive(i == selectedIndex);
        }
    }

    protected override void OnOverlap(GameObject other)
    {
        var entity = other.GetComponent<Entity>();
        if (entity == null || entity == Owner) return;
        
        entity.TakeDamage(damage);
        Destroy(gameObject);
    }

    protected override void OnCollisionEnter(Collision other)
    {
        PlayCollisionSound();
    }
    
    public override void SetDirection(Vector3 direction)
    {
        base.SetDirection(direction);
        
        var randomAxis = Random.onUnitSphere;
        var randomAngularVelocity = speed * 2f * Random.Range(0.75f, 1.75f);
        Rb.angularVelocity = randomAxis * randomAngularVelocity;
    }
}