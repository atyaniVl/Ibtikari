using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleControl : MonoBehaviour
{
    [SerializeField] GameObject Particle;
    GameObject par1, par2;
    Vector3 particlePosition;
    public GameObject ParticleSpawn()
    {
        return Instantiate(Particle, transform.position, Quaternion.identity);
    }
    private void Start()
    {
        par1 = new GameObject();
        par2 = new GameObject();
        par1.transform.parent = this.transform;
        par2.transform.parent = this.transform;
        particlePosition = new Vector3(-164, -23, 63);
        par1.transform.position = particlePosition;
        par2.transform.position = particlePosition;
        StartCoroutine(ParticleSpawnCoroutine());
    }
    IEnumerator ParticleSpawnCoroutine()
    {
        while (true)
        {
            Debug.Log("coroutine started");
            par1 = ParticleSpawn();
            //par1.GetComponent<ParticleSystem>().
            Debug.Log("part 1");
            yield return new WaitForSeconds(15);
            if (par2 is not null)
                Destroy(par2);
            par2 = ParticleSpawn();
            Debug.Log("part 2");
            yield return new WaitForSeconds(15);
            if (par1 is not null)
                Destroy(par1);
        }
    }
}
