using UnityEngine;

public class KillPS : MonoBehaviour
{
    private ParticleSystem ps;
    float time;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        time = ps.main.duration;
    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (ps.isPlaying)
            time -= Time.deltaTime;
        if (time <= 0f)
            Destroy(gameObject);
        Debug.Log("ps time: " + time);
    }
}
