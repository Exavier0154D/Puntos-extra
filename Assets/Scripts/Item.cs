using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType { Vegetal, Basura }
    public ItemType type;

    [Header("Tiempo de vida")]
    public float lifetime = 5f;  // segundos que dura en la tabla

    void Start()
    {
        // Si nadie lo toca, se destruye solo después de X segundos
        Destroy(gameObject, lifetime);
    }
}
