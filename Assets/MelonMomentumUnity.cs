using System;
using UnityEngine;

public class MelonMomentumUnity : MonoBehaviour
{
    public float acc = 0.02f;
    public Vector2 momentumTarget = new(0.0f, 0.0f);
    public Vector2 actualMomentum = new(0.0f, 0.0f);

    public static void setSpeed(GameObject obj, float xSpeed = 0.0f, float ySpeed = 0.0f)
    {
        var updater = obj.GetComponent<MelonMomentumUnity>();
        updater.setSpeed_(xSpeed, ySpeed);
    } 
    
    public static void engineUpdate(GameObject obj)
    {
        var updater = obj.GetComponent<MelonMomentumUnity>();
        updater.updateMomentum();
        updater.move(); 
    }
    
    public void move()
    {
        var position = transform.position;
        position.x += actualMomentum.x;
        position.y += actualMomentum.y;
        transform.position = position;
    }

    public void updateMomentum()
    {
        actualMomentum.x += Math.Sign(momentumTarget.x - actualMomentum.x) * acc;
        actualMomentum.y += Math.Sign(momentumTarget.y - actualMomentum.y) * acc;

        // ADD IF THIS WORKS
        if (Math.Abs(momentumTarget.x) < 0.01f)
        {
            momentumTarget.x = 0.0f;
        }
        if (Math.Abs(momentumTarget.y) < 0.01f)
        {
            momentumTarget.y = 0.0f;
        }
        
        if (Math.Abs(momentumTarget.y - actualMomentum.y) <= acc && momentumTarget.y == 0)
        {
            actualMomentum.y = 0.0f;
        }
        if (Math.Abs(momentumTarget.x - actualMomentum.x) <= acc && momentumTarget.x == 0)
        {
            actualMomentum.x = 0.0f;
        }
    }
    
    public void setSpeed_(float xSpeed, float ySpeed)
    {
        momentumTarget = new Vector2(xSpeed, ySpeed);
        momentumTarget = normalizeVector(momentumTarget, xSpeed);
    }

    public void stop()
    {
        momentumTarget = new Vector2(0.0f, 0.0f);
    }
    
    public static Vector3 normalizeVector(Vector3 vector, float targetMagnitude)
    {
        float currentMagnitude = vector.magnitude;
        if (Math.Abs(currentMagnitude) > Math.Abs(targetMagnitude))
        {
            float scaleFactor = targetMagnitude / currentMagnitude;
            Vector3 normalizedVector = vector * Math.Abs(scaleFactor);
        }
        return vector;
    }
}
