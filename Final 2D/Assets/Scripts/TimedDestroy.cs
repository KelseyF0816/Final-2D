using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    [SerializeField] private float _lifetime = 1.2f;

    private void Start()
    {
        Destroy(gameObject, _lifetime);
    }
}
