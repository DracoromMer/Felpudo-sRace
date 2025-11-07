using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering;

public class FelpudoScript : MonoBehaviour
{
    public float movespeed = 5f;

    public float jumpForce = 5f;

    public float InvibilityTime = 1.5f;
    public Rigidbody2D RB;


    private float CutseceneLimitX = 8;
    Vector2 PlayerVelocity;

    public float invincibilityDeltaTime = 0.15f;
    Animator Anim;
    bool IsOnGround;
    bool IsInvicible = false;
    public GameObject Felpudo;
    public LayerMask Ground;

      public TextMeshProUGUI contaLaranja;

    public BoxCollider2D groundCollider;

    public BarraDeVida barradevida;

    public GameObject GameOverScene;

    public GameObject VictoryScene;
    int Oranges;
    int vidas;

    private SpriteRenderer FelpudoSprite;

    

 

    public int vidasMaxima = 3;

    // Start is called before the first frame update
    void SetCountText()
    {
        contaLaranja.text = "Oranges Collected: " + Oranges.ToString();
        if (Oranges >= 20)
        {
            vencer();
        }
    }
    void Start()
    {
        SetCountText();
        vidas = vidasMaxima;
        Oranges = 0;
        RB = GetComponent<Rigidbody2D>();
        IsOnGround = true;
        barradevida.MarcarVidaMaxima(vidasMaxima);
        FelpudoSprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerVelocity.x = Input.GetAxis("Horizontal") * movespeed;
        PlayerVelocity.y = RB.velocity.y; // mantém o eixo Y atual
        RB.velocity = PlayerVelocity;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }

    }

void Jump()
    {
        RB.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            IsOnGround = false;
    }
    void OnCollisionEnter2D2(Collider2D collision)
    {
        if (Ground == (1 << gameObject.layer))
        {
            IsOnGround = true;
        }
    }
    public void tomarDano(int dano)
    {
        if (IsInvicible == true) return;

        vidas = vidas - dano;
        barradevida.MarcarVida(vidas);
        if (vidas == 0)
        {
            perder();
        }

        StartCoroutine(BecomeTemporarilyInvincible());

    }
    private IEnumerator BecomeTemporarilyInvincible()
    {
        Debug.Log("Player turned invincible!");
        IsInvicible = true;

        for (float i = 0; i < InvibilityTime; i += invincibilityDeltaTime)
    {
            FelpudoSprite.enabled = false;
            yield return new WaitForSeconds(invincibilityDeltaTime);
            FelpudoSprite.enabled = true;
            yield return new WaitForSeconds(invincibilityDeltaTime);
    }

        IsInvicible = false;
        Debug.Log("Player is no longer invincible!");
    }

    public void chuparLaranja()
    {
        Oranges++;
        SetCountText();
    }
    
    void vencer()
    {
        VictoryScene.SetActive(true);
        Debug.Log("Venceu");
        GetComponent<FelpudoScript>().enabled = false;
     
    }
    void perder()
    {
        GameOverScene.SetActive(true);
     Debug.Log("Perdeu");
    }
    void MatarFelpudo()
    {
        Destroy(Felpudo);
    }
}