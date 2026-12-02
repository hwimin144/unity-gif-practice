









using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float health = 50f;
    public float maxHealth = 50f;

    
    public virtual int MaxRespawns => 0;

    
    private int respawnsUsed = 0;

    public void TakeDamage(int value)
    {
        health -= value;

        Debug.Log(gameObject.name + " Health : " + health);

        if (health <= 0)
        {
            Debug.Log(gameObject.name + " Dead!");

            if (respawnsUsed < MaxRespawns)
            {
                Respawn();
            }

            Destroy(gameObject);
        }
    }

    void Respawn()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            Debug.LogError("MainCamera를 찾을 수 없습니다.");
            return;
        }

        float distance = Mathf.Abs(transform.position.z - cam.transform.position.z);

        Vector3 randomPosition = cam.ViewportToWorldPoint(
            new Vector3(
                Random.Range(0.05f, 0.95f),
                Random.Range(0.05f, 0.95f),
                distance
            )
        );

        randomPosition.z = transform.position.z;

        
        Enemy newEnemy = Instantiate(
            this,
            randomPosition,
            transform.rotation
        );

        
        newEnemy.respawnsUsed = respawnsUsed + 1;

        Debug.Log("Enemy Respawn!");
    }

    public float GetHealth()
    {
        return health;
    }

    
    public virtual void HitPlayer(Player player)
    {
        player.TakeDamage(20);
        Destroy(gameObject);
    }
}
