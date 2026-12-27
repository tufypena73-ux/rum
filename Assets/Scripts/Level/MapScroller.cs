using UnityEngine;

// Repeats the decorative map endlessly: the copy left behind moves to the front.
public class MapScroller : MonoBehaviour
{
    private const float Length = 355.76f;
    private const float StartZ = -110f;

    private readonly Transform[] copies = new Transform[2];
    private Transform player;

    public void Init(Transform target)
    {
        player = target;
        GameObject map = Resources.Load<GameObject>("Map/Scenery");
        if (map == null)
        {
            Debug.LogError("MapScroller: Resources/Map/Scenery not found.");
            return;
        }
        for (int i = 0; i < copies.Length; i++)
        {
            copies[i] = Instantiate(map, new Vector3(0f, 0f, StartZ + i * Length), map.transform.rotation, transform).transform;
        }
    }

    private void Update()
    {
        foreach (Transform copy in copies)
        {
            if (copy != null && copy.position.z + Length < player.position.z - 40f)
            {
                copy.position += Vector3.forward * (Length * copies.Length);
            }
        }
    }
}
