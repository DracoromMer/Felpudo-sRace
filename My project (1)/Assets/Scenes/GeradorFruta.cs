using UnityEngine;
using System.Collections;

public class GeradorFruta : MonoBehaviour
{
    // Prefab do inimigo (arraste no Inspector)
    public GameObject frutaPrefab;

    // Intervalo entre spawns (segundos)
    public float intervalo = 3f;

    // Limites de spawn no cenário
    public float limiteX = 8f;
    public float limiteY = 4f;

    // Velocidade de movimento dos inimigos
    public float velocidade = 3f;

    // Limite X para destruir o inimigo ao sair da tela
    public float limiteDestruicaoX = -12f;

    void Start()
    {
        // Começa a gerar inimigos repetidamente
        InvokeRepeating("GerarFruta", 0f, intervalo);
    }

    void GerarFruta()
    {
        // Define posição de spawn (à direita da tela)
        float x = limiteX;
        float y = Random.Range(-limiteY, limiteY);
        Vector2 posicaoAleatoria = new Vector2(x, y);

        // Instancia o inimigo
        GameObject Fruta = Instantiate(frutaPrefab, posicaoAleatoria, Quaternion.identity);

        // Inicia o movimento automático (corrotina)
        StartCoroutine(MoverFruta(Fruta));
    }

    IEnumerator MoverFruta(GameObject Fruta)
    {
        while (Fruta != null)
        {
            // Move o inimigo da direita para a esquerda
            Fruta.transform.Translate(Vector2.left * velocidade * Time.deltaTime);

            // Se o inimigo sair do limite visível, destrói o objeto
            if (Fruta.transform.position.x < limiteDestruicaoX)
            {
                Destroy(Fruta);
                yield break; // Sai da corrotina
            }

            yield return null; // Espera o próximo frame
        }
    }
}
