using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelPosition : MonoBehaviour
{
    private Vector3 originalLocalPos;

    void Start()
    {
        // I-save ang original position sa simula
        originalLocalPos = transform.localPosition;
    }

    void LateUpdate()
    {
        // I-lock ang position every frame
        transform.localPosition = originalLocalPos;
    }
}