using UnityEngine;

public class CharacterVisual : MonoBehaviour
{
    [SerializeField] private float targetHeight = 1.7f;

    public Animator Animator { get; private set; }

    public void EnsureBuilt()
    {
        if (Animator != null) return;

        GameObject model = Resources.Load<GameObject>("Character/character-medium");
        if (model == null)
        {
            Debug.LogError("CharacterVisual: character model not found in Resources/Character.");
            return;
        }

        GameObject character = Instantiate(model, transform);
        character.name = "KenneyCharacter";
        character.transform.localPosition = Vector3.zero;

        Animator = character.GetComponentInChildren<Animator>(true);
        if (Animator == null) Animator = character.AddComponent<Animator>();
        Animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("Character/PlayerAnimator");
        Animator.applyRootMotion = false;

        Material material = Resources.Load<Material>("Character/CharacterMaterial");
        Renderer[] renderers = character.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return;
        foreach (Renderer r in renderers) r.sharedMaterial = material;

        Bounds bounds = TotalBounds(renderers);
        if (bounds.size.y > 0.001f) character.transform.localScale *= targetHeight / bounds.size.y;

        bounds = TotalBounds(renderers);
        character.transform.position += transform.position - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
    }

    private static Bounds TotalBounds(Renderer[] renderers)
    {
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
        return bounds;
    }
}
