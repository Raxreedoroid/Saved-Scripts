using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(ParticleSystem))]
public class LightParticles : MonoBehaviour
{
    public GameObject prefab;

    private ParticleSystem ps;
    private List<GameObject> instances = new List<GameObject>();
    private ParticleSystem.Particle[] particles;

    // Start is called before the first frame update
    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        particles = new ParticleSystem.Particle[ps.main.maxParticles];
    }

    // Update is called once per frame
    void Update()
    {
        int count = ps.GetParticles(particles);
        

        while (instances.Count < count)
        {
            instances.Add(Instantiate(prefab, ps.transform));
        }

        bool worldSpace = (ps.main.simulationSpace == ParticleSystemSimulationSpace.World);
        for (int i = 0; i < instances.Count; i++)
        {
            if (i < count)
            {
                Vector3 pos = new Vector3(particles[i].position.x, particles[i].position.y);
                if (worldSpace) instances[i].transform.position = pos;
                else instances[i].transform.localPosition = pos;
                instances[i].SetActive(true);
            }
            else
            {
                instances[i].SetActive(false);
            }
        }
    }
}
