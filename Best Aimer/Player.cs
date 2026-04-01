using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float magnitudeScale;
    public Gun gun;
    public AimTrial aim;
    Camera cam;
    GameManager gm;
    public bool enable;
    internal bool shot;
    // Start is called before the first frame update
    void Start()
    {
        cam = FindObjectOfType<Camera>();
        gm = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        enable = gm.turns % 2 == 0;

        Vector3 mPos = cam.ScreenToWorldPoint(Input.mousePosition);
        float x = Mathf.Clamp(mPos.x, 0, float.MaxValue);
        float y = Mathf.Clamp(mPos.y, 0, float.MaxValue);
        Vector3 dir = (new Vector3(x, y) - transform.position);
        float rot = Mathf.Clamp(Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg, 5, 85);
        float vel = Mathf.Clamp(dir.magnitude / magnitudeScale, 0, 30); //Max Velocity = 45
        aim.enable = enable;
        if (enable && !shot)
        {
            gun.r = rot;
            gun.v = vel;
            aim.vel = vel;
            aim.rot = rot;

            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                gun.Shoot(false);
                shot = true;
                //gm.NextTurn();
            }

        }
    }
}
