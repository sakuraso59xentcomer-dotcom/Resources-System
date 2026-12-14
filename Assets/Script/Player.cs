using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public static Player Instance;
    [SerializeField] private float speed = 5f;
    private Vector2 _input;
    private Rigidbody2D _rb;
    private BoxCollider2D _boxCollider2D;
    private float _maxTimeDelayDamage = 0.1f;
    private float _timeDelayDamage;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _boxCollider2D = GetComponent<BoxCollider2D>();
        Instance = this;
        _timeDelayDamage = _maxTimeDelayDamage;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Resources"))
        {
            ResourcesNode resourcesNode = collision.GetComponent<ResourcesNode>();
            resourcesNode.Damage(1);
        }
    }
    private void Update()
    {
        if (_timeDelayDamage > 0) _timeDelayDamage -= Time.deltaTime;
        if (_timeDelayDamage <= 0 && Input.GetMouseButtonDown(1))
        {
            StartCoroutine(ActiviseldBox());
            _timeDelayDamage = _maxTimeDelayDamage;
        }
        _input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        if (_input.x > 0) transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        else if (_input.x < 0) transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _input * speed;
    }
    private IEnumerator ActiviseldBox()
    {
        _boxCollider2D.enabled = true;
        yield return new WaitForSeconds(0.1f);
        _boxCollider2D.enabled = false;
    }
}