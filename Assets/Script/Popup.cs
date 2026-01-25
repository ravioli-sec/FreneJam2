using System.Collections;
using TMPro;
using UnityEngine;

public class Popup : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(popup());
    }

    private IEnumerator popup()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
