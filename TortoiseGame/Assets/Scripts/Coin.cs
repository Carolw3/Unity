using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CircleCollider2D))]
public class Coin : MonoBehaviour
{
    [SerializeField] float _points = 1;
    [SerializeField] Sprite _powerSprite;  

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) { return; }

        CoinManager.AddAmount(_points);
        collision.gameObject.GetComponent<BasicMove>().velocity += 1f;

        collision.gameObject.GetComponent<PlayerHealth>().StartCoroutine(
            ChangeSprite(collision.gameObject.GetComponent<SpriteRenderer>())
        );

        gameObject.SetActive(false);
    }

    IEnumerator ChangeSprite(SpriteRenderer sr)
    {
        Sprite originalSprite = sr.sprite;
        sr.sprite = _powerSprite;
        yield return new WaitForSeconds(0.3f);
        sr.sprite = originalSprite;
    }
}