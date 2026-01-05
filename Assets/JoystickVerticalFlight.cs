using UnityEngine;
using UnityEngine.InputSystem;

public class JoystickVerticalFlight : MonoBehaviour
{
    // Référence à l'action du joystick (Input System)
    public InputActionReference verticalMoveAction;

    // Référence au composant qui gère les déplacements physiques
    public CharacterController characterController;

    // Vitesse de montée/descente
    public float verticalSpeed = 2.0f;

    void Update()
    {
        // Vérifie si l'action est assignée pour éviter un crash
        if (verticalMoveAction == null || characterController == null) return;

        // Lecture de la valeur du joystick (X, Y)
        Vector2 input = verticalMoveAction.action.ReadValue<Vector2>();

        // On ne s'intéresse qu'à l'axe vertical (Y) du joystick
        float vertical = input.y;

        // "Deadzone" : Si on pousse le joystick de plus de 10% (0.1)
        if (Mathf.Abs(vertical) > 0.1f)
        {
            // On calcule le mouvement : Vers le haut * valeur du joystick * vitesse
            Vector3 move = Vector3.up * vertical * verticalSpeed;

            // On applique le mouvement
            characterController.Move(move * Time.deltaTime);
        }
    }
}
