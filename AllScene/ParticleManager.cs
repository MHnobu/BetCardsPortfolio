using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class ParticleManager : MonoBehaviour
{
    [SerializeField] private GameObject _touchParticle;
    [SerializeField] private GameObject _HoldParticle;
    private Transform _parentTransform;

    public static ParticleManager Instance;
    void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }

        _parentTransform = this.gameObject.transform;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = 10.0f;
            Vector3 objPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            Instantiate(_touchParticle, objPosition, quaternion.identity, _parentTransform);
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = 10.0f;
            Vector3 objPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            Instantiate(_HoldParticle, objPosition, quaternion.identity, _parentTransform);
        }
    }
}
