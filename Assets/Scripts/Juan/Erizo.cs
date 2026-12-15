using UnityEngine;

// Erizo de mar que sube y baja de la roca de abajo a la de arriba sin parar. Autor: Juan Araujo.
public class Erizo : CriaturaMarina
{
    [SerializeField] private bool empiezaBajando;

    private int direccion = 1;
    private float mitadAlto;

    private void Start()
    {
        mitadAlto = GetComponent<Collider2D>().bounds.extents.y;
        // Dos erizos juntos, uno subiendo y otro bajando, obligan a calcular el momento de cruzar.
        if (empiezaBajando)
            direccion = -1;
    }

    protected override void Mover()
    {
        // Si justo delante hay roca, da la vuelta.
        if (HayRocaDelante(Vector2.up * direccion, mitadAlto + 0.05f))
            direccion = -direccion;

        transform.position += Vector3.up * direccion * Velocidad * Time.deltaTime;
    }
}
