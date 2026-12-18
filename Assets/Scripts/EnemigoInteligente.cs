using UnityEngine;

public class EnemigoInteligente : MonoBehaviour
{
    public enum Estado { Patrullando, Persiguiendo, Regresando }

    [Header("Ruta de patrulla (PingPong)")]
    [SerializeField] private Transform posA;
    [SerializeField] private Transform posB;
    [SerializeField] private float speed = 3f;
    [Tooltip("Segundos que espera al llegar a cada punto.")]
    [SerializeField] private float pausaEnPunto = 1f;

    [Header("Seguimiento (Follower)")]
    [SerializeField] private Transform targetCharacter;
    [Tooltip("Distancia mínima: dentro de este radio el enemigo deja de avanzar.")]
    [SerializeField] private float minDistnce = 1.5f;
    [Tooltip("Velocidad durante la persecución (puede ser mayor que la de patrulla).")]
    [SerializeField] private float velocidadPersecucion = 4f;

    [Header("Visión (Looking)")]
    [Tooltip("Campo de visión TOTAL en grados. 90° => umbral cos(45°) ≈ 0.707")]
    [Range(1f, 360f)]
    [SerializeField] private float anguloVision = 90f;
    [Tooltip("Distancia máxima a la que el enemigo puede detectar al personaje.")]
    [SerializeField] private float alcanceVision = 8f;

    [Header("Abandono de la persecución")]
    [Tooltip("Opción C: X unidades desde el punto donde dejó la patrulla.")]
    [SerializeField] private float distanciaMaxDesdePatrulla = 7f;
    [Tooltip("Opción A: si el personaje se aleja más que esto, se rinde.")]
    [SerializeField] private float distanciaPerderObjetivo = 12f;
    [Tooltip("Segundos tras volver a patrullar en los que no vuelve a detectar (evita ciclos).")]
    [SerializeField] private float esperaTrasRetorno = 1.5f;

    [Header("Orientación")]
    [SerializeField] private float velocidadGiro = 540f; // grados por segundo

    //Estado interno
    private Vector3 target;                 
    private Vector3 ultimaPosicionPatrulla; 
    private Estado estado = Estado.Patrullando;
    private float tiempoSinDetectar;  
    private float  tiempoPausa;      

    public Estado EstadoActual => estado;

    private void Start()
    {
        if (posA == null || posB == null)
        {
            Debug.LogError("EnemigoInteligente: asigna posA y posB en el Inspector.", this);
            enabled = false;
            return;
        }
        // Si no se asignó en el Inspector, busca al jugador en la escena.
        if (targetCharacter == null)
        {
            PlayerMovement jugador = FindAnyObjectByType<PlayerMovement>();
            if (jugador != null) targetCharacter = jugador.transform;
            else Debug.LogWarning("EnemigoInteligente: no hay targetCharacter ni PlayerMovement en la escena.", this);
        }

        target = posB.position;
        ultimaPosicionPatrulla = transform.position;
    }

    private void Update()
    {
        Vector3 posicionAnterior = transform.position;

        switch (estado)
        {
            case Estado.Patrullando:
                tiempoSinDetectar -= Time.deltaTime;
                if (tiempoSinDetectar <= 0f && Looking())
                {
                    ultimaPosicionPatrulla = transform.position;
                    CambiarEstado(Estado.Persiguiendo);
                }
                else
                {
                    PingPong();
                }
                break;

            case Estado.Persiguiendo:
                if (DebeAbandonar())
                {
                    CambiarEstado(Estado.Regresando);
                }
                else
                {
                    Follower();
                }
                break;

            case Estado.Regresando:
        
                Regresar();
                break;
        }

        Orientar(posicionAnterior);
    }

    // 01 PingPong(): ida y vuelta entre A y B, con pausa en cada extremo
    private void PingPong()
    {
        // Si esta en pausa, solo descuenta tiempo y no se mueve
        if (tiempoPausa > 0f)
        {
            tiempoPausa -= Time.deltaTime;
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position,
            target, speed * Time.deltaTime);

        Vector3 goals = target - transform.position;
        if (goals.sqrMagnitude < .001f)
        {
            target = (target == posB.position) ? posA.position : posB.position;
            tiempoPausa = pausaEnPunto; // empieza la pausa
        }
    }

    // 02 Follower(): seguir al personaje respetando la distancia mínima
    private void Follower()
    {
        if (targetCharacter == null) return;
        // El pivote del personaje está en los pies: se conserva la altura del enemigo
        // para que no se hunda en el suelo ni suba cuando el jugador salta.
        Vector3 destino = targetCharacter.position;
        destino.y = transform.position.y;

        Vector3 direction = destino - transform.position;
        if (direction.sqrMagnitude > minDistnce * minDistnce)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                destino,
                velocidadPersecucion * Time.deltaTime
            );
        }
    }

    // 03-A / Looking(): detección con producto punto
    private bool Looking()
    {
        if (targetCharacter == null) return false;

        Vector3 haciaPersonaje = targetCharacter.position - transform.position;
        haciaPersonaje.y = 0f;

        float distanciaCuadrada = haciaPersonaje.sqrMagnitude;

        if (distanciaCuadrada < 0.0001f) return true;


        if (distanciaCuadrada > alcanceVision * alcanceVision) return false;

        Vector3 direccion = haciaPersonaje.normalized;
        Vector3 frente = transform.forward;
        frente.y = 0f;
        frente.Normalize();

        // Con vectores unitarios: Dot = cos(ángulo entre ellos)
        float punto = Vector3.Dot(frente, direccion);

        // El ángulo configurado es el campo TOTAL, por eso se usa la mitad.
        float umbral = Mathf.Cos(anguloVision * 0.5f * Mathf.Deg2Rad);

        return punto >= umbral;
    }

    // 03-B / Condición de abandono (opciones C + A)
    private bool DebeAbandonar()
    {
        if (targetCharacter == null) return true;

        // C: ¿me alejé demasiado del lugar donde dejé la patrulla?
        Vector3 desdePatrulla = transform.position - ultimaPosicionPatrulla;
        if (desdePatrulla.sqrMagnitude > distanciaMaxDesdePatrulla * distanciaMaxDesdePatrulla)
            return true;

        // A: ¿el personaje escapó muy lejos?
        Vector3 haciaPersonaje = targetCharacter.position - transform.position;
        if (haciaPersonaje.sqrMagnitude > distanciaPerderObjetivo * distanciaPerderObjetivo)
            return true;

        return false;
    }

    // Retorno físico a la ruta y reanudación de PingPong()
    private void Regresar()
    {
        transform.position = Vector3.MoveTowards(transform.position,
            ultimaPosicionPatrulla, speed * Time.deltaTime);

        Vector3 faltante = ultimaPosicionPatrulla - transform.position;
        if (faltante.sqrMagnitude < .001f)
        {
            tiempoSinDetectar = esperaTrasRetorno;
            CambiarEstado(Estado.Patrullando);
        }
    }

    private void CambiarEstado(Estado nuevo)
    {
        if (estado == nuevo) return;
        Debug.Log($"[Enemigo] {estado} -> {nuevo}");
        estado = nuevo;
    }

    private void Orientar(Vector3 posicionAnterior)
    {
        Vector3 mirar = transform.position - posicionAnterior;
        if (mirar.sqrMagnitude < 0.000001f && estado == Estado.Persiguiendo && targetCharacter != null)
            mirar = targetCharacter.position - transform.position;

        mirar.y = 0f;
        if (mirar.sqrMagnitude < 0.000001f) return;

        Quaternion objetivo = Quaternion.LookRotation(mirar.normalized, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, objetivo,
            velocidadGiro * Time.deltaTime);
    }

    // Ayudas visuales en la vista Scene
    private void OnDrawGizmos()
    {
        if (posA != null && posB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(posA.position, posB.position);
            Gizmos.DrawWireSphere(posA.position, 0.3f);
            Gizmos.DrawWireSphere(posB.position, 0.3f);
        }

        // Cono de visión
        Gizmos.color = estado == Estado.Persiguiendo ? Color.red : Color.yellow;
        Vector3 frente = transform.forward;
        Vector3 izq = Quaternion.Euler(0f, -anguloVision * 0.5f, 0f) * frente;
        Vector3 der = Quaternion.Euler(0f, anguloVision * 0.5f, 0f) * frente;
        Gizmos.DrawLine(transform.position, transform.position + izq * alcanceVision);
        Gizmos.DrawLine(transform.position, transform.position + der * alcanceVision);

        // Distancia mínima
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, minDistnce);

        // Radio de abandono alrededor de la última posición de patrulla
        if (Application.isPlaying && estado != Estado.Patrullando)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(ultimaPosicionPatrulla, distanciaMaxDesdePatrulla);
        }
    }
}
