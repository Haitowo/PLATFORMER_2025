using FMOD;
using UnityEngine;
using UnityEngine.Rendering;

public class GhostTrail : MonoBehaviour
{
    private float _Lifetime = 0.35f;
    private float _Timer = 0;
    public bool enableDestroy = false;

    private void Update()
    {
        _Timer += Time.deltaTime;

        if (_Timer > _Lifetime)
        {
            gameObject.SetActive(false);
            _Timer = 0;
        }

    }

    private void OnDisable()
    {
       
    }

}
