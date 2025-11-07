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
           
        if (RigidB.transform.position.y >= limitY)
        {
            RigidB.velocity = new Vector2(0, 0);
            IsInCutscene = false;
            AfterStomp = false;
            midstomp = false;
                    StartCoroutine(Stompar());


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

    IEnumerator Stompar()
    {
        RigidB.constraints = RigidbodyConstraints2D.FreezePositionX;
        float height = Random.Range(-2, 4);
        transform.position = new Vector2(9, height);
        yield return new WaitForSeconds(10);
                    StartCoroutine(Stompar());

    }
 
}
