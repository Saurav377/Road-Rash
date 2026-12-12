using System.Collections;
using UnityEngine;

public class HitBox : MonoBehaviour
{

    BoxCollider hitbox;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hitbox = GetComponent<BoxCollider>();
        hitbox.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            StartCoroutine(HitBoxEnable());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("npc")){
            other.GetComponent<NPCBike>().Hurt();
        }
    }

    IEnumerator HitBoxEnable()
    {
        hitbox.enabled = true;
        yield return new WaitForSeconds(1.5f);
        hitbox.enabled = false;
    }
}
