using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Personagem : MonoBehaviour {
    private Animator controleAnimacao;
    private float velocidade = 0.01f;
	private void Start()
	{
        controleAnimacao = GetComponent<Animator>();
	}

	private void Update()
	{
        Vector3 direcao = new Vector3();
        direcao.y = Input.GetAxis("Vertical");
        direcao.x = Input.GetAxis("Horizontal");

        transform.position += direcao * velocidade;
        bool estouAndando = direcao.magnitude != 0;
        controleAnimacao.SetBool("EstaAndando", estouAndando);
        controleAnimacao.SetFloat("VelocidadeX", direcao.x);
        controleAnimacao.SetFloat("VelocidadeY", direcao.y);
    }
}
