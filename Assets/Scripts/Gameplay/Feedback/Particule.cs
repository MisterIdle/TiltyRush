
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class Particule : MonoBehaviour
    {
        private ParticleSystem particuleSystem;

        private void Awake()
        {
            particuleSystem = GetComponent<ParticleSystem>();
        }

        private void Update()
        {
            if (particuleSystem == null || !particuleSystem.IsAlive(true))
                Destroy(gameObject);
        }
    }
}
