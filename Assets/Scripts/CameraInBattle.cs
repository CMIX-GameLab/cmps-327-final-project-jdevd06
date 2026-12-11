using UnityEngine;
using UnityEngine.InputSystem;

public class CameraInBattle : MonoBehaviour
{
    public bool inBattle = false, wasNotBattling = true;   // enables WASD camera control. currently affects nothing if deactivated
    public float rotationSpeed;
    float rotY;        // positive : clockwise around pivot. negative : counterclockwise around pivot
    bool changed;

    public GameObject cam;

    void Awake()
    {
        if (rotationSpeed > 100 ||  rotationSpeed < 1) rotationSpeed = Mathf.Clamp(rotationSpeed, 1, 100);
    }

    void Update()
    {
        if (!inBattle) return;      // skip to not waste resources
        if (wasNotBattling) // initialize camera for battle
        {
            wasNotBattling = false;
            cam.transform.position = new Vector3(0, 19.8f, -19.8f);
            cam.transform.LookAt(transform.position);
        }
        var kb = Keyboard.current;
        rotY = 0;  // default
        changed = false;
        if (kb.aKey.isPressed) rotY += 1;
        if (kb.dKey.isPressed) rotY -= 1;
        if (rotY != 0) changed = true;
    }

    void FixedUpdate()
    {
        if (!inBattle || !changed) return;      // skip to not waste resources

        transform.Rotate(0f, rotY * rotationSpeed * Time.fixedDeltaTime, 0f);
    }
    
    // to be called by TurnManager
    public void SwitchCamState(bool battleState)
    {
        bool temp = inBattle;
        inBattle = battleState;
        if (temp && !inBattle) wasNotBattling = true;
    }
}
