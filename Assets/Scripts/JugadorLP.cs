// Movimiento simple del personaje en el plano XZ (WASD o flechas).
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class JugadorLP : MonoBehaviour
{
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float limiteMapa = 14f;

    private void Update()
    {
        Vector2 entrada = LeerEntrada();
        Vector3 mov = new Vector3(entrada.x, 0f, entrada.y);
        if (mov.sqrMagnitude > 1f) mov.Normalize();

        Vector3 p = transform.position + mov * velocidad * Time.deltaTime;
        p.x = Mathf.Clamp(p.x, -limiteMapa, limiteMapa);
        p.z = Mathf.Clamp(p.z, -limiteMapa, limiteMapa);
        transform.position = p;

        if (mov.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(mov, Vector3.up);
    }

    private static Vector2 LeerEntrada()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f)
                - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
        float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f)
                - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);
        return new Vector2(x, y);
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
    }
}
