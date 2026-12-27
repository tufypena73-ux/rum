using UnityEngine;

[ExecuteAlways]
public class CharacterVisual : MonoBehaviour
{
    [SerializeField] private GameObject characterPrefab;
    [SerializeField] private RuntimeAnimatorController animatorController;
    [SerializeField] private Material characterMaterial;
    [SerializeField] private float targetHeight = 1.7f;

    public Animator Animator { get; private set; }
    private bool built;

    private void OnEnable()
    {
        EnsureBuilt();
    }

    public void EnsureBuilt()
    {
        if (built || characterPrefab == null) return;
        Transform existing = transform.Find("KenneyCharacter");
        if (existing != null)
        {
            built = true;
            Animator = existing.GetComponentInChildren<Animator>(true);
            return;
        }
        built = true;

        GameObject character = Instantiate(characterPrefab, transform);
        character.name = "KenneyCharacter";
        character.transform.localPosition = Vector3.zero;
        character.transform.localRotation = Quaternion.identity;
        character.transform.localScale = Vector3.one;

        Animator = character.GetComponentInChildren<Animator>(true);
        if (Animator == null) Animator = character.AddComponent<Animator>();
        Animator.runtimeAnimatorController = animatorController;
        Animator.applyRootMotion = false;
        Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        Renderer[] renderers = character.GetComponentsInChildren<Renderer>(true);
        if (characterMaterial != null)
        {
            foreach (Renderer renderer in renderers)
            {
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++) materials[i] = characterMaterial;
                renderer.sharedMaterials = materials;
            }
        }

        if (renderers.Length == 0) return;
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        if (bounds.size.y > 0.001f)
        {
            float scale = targetHeight / bounds.size.y;
            character.transform.localScale = Vector3.one * scale;
        }

        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        Vector3 offset = transform.position - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        character.transform.position += offset;
    }
}
