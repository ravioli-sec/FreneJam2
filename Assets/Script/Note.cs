using System.Collections;
using UnityEngine;

public class Note : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator anim;
    [SerializeField] Collider2D coll;
    [SerializeField] GameObject missed;
    private Vector2 direction;
    private bool stop = false;

    public bool isClicked;

    public float speed => 1 / (60 / General.BPM) * 2;

    void Start()
    {
        direction = Vector2.zero - new Vector2(transform.position.x, transform.position.y).normalized;
    }

    void Update()
    {
        if(!stop)
        {
            rb.linearVelocity = speed * direction;
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player" && !stop)
        {
            GameObject inst = Instantiate(missed, GameObject.Find("Canvas").transform);
            inst.transform.position = transform.position;
            Destroy(gameObject);
        }
    }

    public void Clicked()
    {
        StartCoroutine(_Clicked());
    }

    public IEnumerator _Clicked()
    {
        stop = true;
        anim.SetTrigger("click");
        coll.offset += new Vector2(100, 100);
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
}
