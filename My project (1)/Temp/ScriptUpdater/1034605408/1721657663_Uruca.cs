using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Uruca : MonoBehaviour
{
    // Start is called before the first frame update
    public float CutsceneSpeed = 5f;

    public float fallSpeed = 5f;

    public float MoveSpeed = 5f;

    public float limitY = 4.19f;

    public Rigidbody2D RigidB;

    Vector2 UrucaVelocity;

    public float distance;

    public GameObject Felpudo;
    bool IsInCutscene = true;
    bool midstomp = false;
    bool Trocalado = true;

    bool AfterStomp = false;

    private SpriteRenderer SR;


    void Start()
    {
        RigidB.AddForce(Vector2.up * CutsceneSpeed * 2f, ForceMode2D.Force);
        SR = GetComponent<SpriteRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (AfterStomp == true)
        {
            Rise();
        }
           
        if (RigidB.transform.position.y >= limitY)
        {
            RigidB.velocity = new Vector2(0, 0);
            IsInCutscene = false;
            AfterStomp = false;
            midstomp = false;
            Invoke("Stompar", 0.5f);
            GetComponent<Collider>().isTrigger = false;

        }
        if (IsInCutscene == false && Trocalado == true && AfterStomp == false)
        {
            MoveEsquerda();
        }

        if (IsInCutscene == false && Trocalado == false && AfterStomp == false) 
        {
            MoveDireita();
        }

        if (RigidB.transform.position.x <= -11f)
        {
            Trocalado = false;
            SR.flipX = true;
        }

        if (RigidB.transform.position.x >= 11f)
        {
            Trocalado = true;
            SR.flipX = false;
        }

    }

    public void MoveEsquerda()
    {
        transform.Translate(Vector2.left * Time.deltaTime * MoveSpeed);
    }

    public void MoveDireita()
    {
        transform.Translate(Vector2.right * Time.deltaTime * MoveSpeed);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Felpudo"))
        {
            collision.gameObject.GetComponent<FelpudoScript>().tomarDano(1);
        }
    }

    public void Stompar()
    {
        if (midstomp == true) return;
        float randomTime = Random.Range(5, 10);
        transform.position = new Vector2(transform.position.x, 3);
        IsInCutscene = false;
        midstomp = true;
        RigidB.velocity = new Vector2(0, 0);
        Invoke("RandomThing", randomTime);
        StartCoroutine(OnStartFall());

    }
    IEnumerator OnStartFall()
    {

        RigidB.gravityScale = 1f;

            if (transform.position.y <= -2)
        {
            Rise();
            AfterStomp = true;
            RigidB.gravityScale = 0f;
            }

            yield return null;
    }
    public void Rise()
    {
        RigidB.AddForce(Vector2.up * CutsceneSpeed, ForceMode2D.Force);
    }
}
