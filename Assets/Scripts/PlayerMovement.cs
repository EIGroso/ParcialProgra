using Fusion;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public float velocidad = 5f;
    public float gravedad = -30f;
    public Transform groundCheck;
    public float groundDistance = 0.3f;
    public LayerMask groundMask;

    private CharacterController _cc;
    private float velocidadY;

    public override void Spawned()
    {
        _cc = GetComponent<CharacterController>();
    }

    public override void FixedUpdateNetwork()
    {
        if (GetInput(out MyNetworkInput input))
        {
            transform.rotation = Quaternion.Euler(0, input.RotacionY, 0);

            bool enSuelo = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
            if (enSuelo && velocidadY < 0) velocidadY = -2f;
            velocidadY += gravedad * Runner.DeltaTime;

            Vector3 dir = transform.forward * input.DireccionMovimiento.z + transform.right * input.DireccionMovimiento.x;
            _cc.Move((dir * velocidad + Vector3.up * velocidadY) * Runner.DeltaTime);
        }
    }
}