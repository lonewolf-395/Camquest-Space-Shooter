
using UnityEngine;

public class ExplosionSelfDestruction : MonoBehaviour
{
    // Start is called before the first frame update

    public float Delay = 1f;
    void Start()
    {
        Destroy(gameObject,Delay);
    }

}
