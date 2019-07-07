using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class UILevelUpParticles : MonoBehaviour
{
    [SerializeField] ParticleSystem[] particles;

    private void Start()
    {
        StartCoroutine(CheckParticlesDoneRoutine());
    }

    private IEnumerator CheckParticlesDoneRoutine()
    {
        while (particles.Any(p => p.IsAlive()))
            yield return new WaitForSeconds(0.25f);

        // remove self
        Destroy(gameObject);
    }
}
