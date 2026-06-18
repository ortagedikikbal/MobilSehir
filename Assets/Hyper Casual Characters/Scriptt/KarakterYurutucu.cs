using UnityEngine;
using UnityEngine.AI;

public class KarakterYurutucu : MonoBehaviour
{
    private NavMeshAgent agent;
    public float yürümeYarýçapý = 20f; // Karakterin ne kadar uzaða gidebileceði

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        YeniHedefBul();
    }

    void Update()
    {
        // Karakter hedefine ulaþtýysa veya çok yaklaþtýysa yeni bir hedef seç
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            YeniHedefBul();
        }
    }

    void YeniHedefBul()
    {
        // Karakterin etrafýnda rastgele bir nokta seçer
        Vector3 rastgeleYön = Random.insideUnitSphere * yürümeYarýçapý;
        rastgeleYön += transform.position;

        NavMeshHit hit;
        // Seçilen rastgele noktanýn mavi zeminde (NavMesh) karþýlýðý var mý diye bakar
        if (NavMesh.SamplePosition(rastgeleYön, out hit, yürümeYarýçapý, 1))
        {
            Vector3 finalHedef = hit.position;
            agent.SetDestination(finalHedef); // Karakteri o noktaya yürütür
        }
    }
}