using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Countdown : MonoBehaviour
{
    [SerializeField] GameObject two;
    [SerializeField] GameObject one;

    void Start()
    {
        StartCoroutine(count());
    }

    private IEnumerator count()
    {
        yield return new WaitForSeconds(1f);
        two.SetActive(true);
        yield return new WaitForSeconds(1f);
        one.SetActive(true);
        SceneManager.LoadScene(2);
    }
}
