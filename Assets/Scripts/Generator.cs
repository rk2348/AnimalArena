using UnityEngine;

public class Generator : MonoBehaviour
{
    public GameObject[] itemPrefab;
    float span = 3.0f;
    float delta = 0;

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;

            if (itemPrefab == null || itemPrefab.Length == 0) return;

            int index = Random.Range(0, itemPrefab.Length);
            GameObject go = Instantiate(itemPrefab[index]);

            int px = Random.Range(-6, 7);

            go.transform.position = new Vector3(px, 1, 3);
        }
    }
}