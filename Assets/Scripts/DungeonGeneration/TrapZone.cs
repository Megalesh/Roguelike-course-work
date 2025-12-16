using UnityEngine;

public class TrapZone : MonoBehaviour
{
    public enum ZoneType { Damage, Disarm }
    public ZoneType zoneType;

    private TrapController _controller;

    void Awake()
    {
        _controller = GetComponentInParent<TrapController>();
        if (_controller == null)
            Debug.LogError("TrapController не найден в родителях!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _controller?.OnPlayerEnterZone(zoneType);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _controller?.OnPlayerExitZone(zoneType);
        }
    }
}