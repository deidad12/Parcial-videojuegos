using UnityEngine;

public class Calculadora : MonoBehaviour
{
    public int numero1 = 10;
    public int numero2 = 5;

    void Start()
    {
        this.Sumar();
        this.Restar();
        this.Multiplicar();
        this.Dividir();
    }

    public void Sumar()
    {
        int resultado = numero1 + numero2;
        Debug.Log("Suma: " + resultado);
    }

    public void Restar()
    {
        int mayor = Mathf.Max(numero1, numero2);
        int menor = Mathf.Min(numero1, numero2);

        int resultado = mayor - menor;
        Debug.Log("Resta: " + resultado);
    }

    public void Multiplicar()
    {
        int resultado = numero1 * numero2;
        Debug.Log("Multiplicación: " + resultado);
    }

    public void Dividir()
    {
        int mayor = Mathf.Max(numero1, numero2);
        int menor = Mathf.Min(numero1, numero2);

        if (menor == 0)
        {
            Debug.Log("No se puede dividir entre cero.");
        }
        else
        {
            float resultado = (float)mayor / menor;
            Debug.Log("División: " + resultado);
        }
    }
}