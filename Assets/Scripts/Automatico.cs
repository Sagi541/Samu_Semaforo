using UnityEngine;
// Poner Syste.collections para llamar a las corrutinas 
using System.Collections;

//Este coso es pa que fufe
public class Automatico : MonoBehaviour
{
    public GameObject[] BloquesColores;
    public bool flag;
    private Coroutine Coruotine_Funcion1;


    //Corrutina Rotar automatico 
    private IEnumerator CorrtuinaRotarAutomatico()
    {
        CambiarRojo();
        // poner lo de yield return en los decimales poner f por el siema ej: 1.3f
        yield return new WaitForSeconds(2.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(2.5f);
        CambiarVerde();
        yield return new WaitForSeconds(2.5f);
        flag = false;
        RotarAutomatico();
    }
    public void RotarAutomatico()
    {
        if (flag == false)
        {
            flag = true;
            Coruotine_Funcion1 = StartCoroutine(CorrtuinaRotarAutomatico());

        }


    }
    public void CambiarRojo()
    {
        //Enciende el indice 0 del array de bloques

        BloquesColores[0].SetActive(true);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        //Enciende el indice 1 del array de bloques

        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
    public void CambiarAmarillo()
    {
        //Enciende el indice 2 del array de bloques

        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }

    public void DetenerAutomatico()
    {
    //detiene una corrutina en especifico en este caso la funcion 1
    StopCoroutine(Coruotine_Funcion1);
        //buena practia para deternerlo
        Coruotine_Funcion1 = null;
        flag = false;
    }
}
