using System;
using System.Collections;
using UnityEngine;

namespace RickshawFleetEmpire
{
    /// <summary>Collects "Cash"-tagged bundles on trigger and shows a floating +₹ text. Totals are exposed through static events; no dependency on any other project script.</summary>
    public class CashCollector : MonoBehaviour
    {
        [Header("Cash")]
        public int cashPerBundle = 10;
        public int totalCash;

        [Header("Floating Text")]
        public GameObject floatingTextPrefab;
        public float floatRiseSpeed = 1.5f;
        public float floatLifetime = 1.2f;

        public static event Action<int> OnCashCollected;
        public static event Action<int> OnTotalCashChanged;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Cash")) CollectBundle(other.gameObject);
        }

        private void CollectBundle(GameObject bundle)
        {
            totalCash += cashPerBundle;
            SpawnFloatingText(bundle.transform.position, cashPerBundle);
            Destroy(bundle);
            OnCashCollected?.Invoke(cashPerBundle);
            OnTotalCashChanged?.Invoke(totalCash);
        }

        public void AddCash(int amount)
        {
            if (amount <= 0) return;
            totalCash += amount;
            SpawnFloatingText(transform.position + Vector3.up * 1.5f, amount);
            OnCashCollected?.Invoke(amount);
            OnTotalCashChanged?.Invoke(totalCash);
        }

        public bool SpendCash(int amount)
        {
            if (amount <= 0 || totalCash < amount) return false;
            totalCash -= amount;
            OnTotalCashChanged?.Invoke(totalCash);
            return true;
        }

        private void SpawnFloatingText(Vector3 position, int amount)
        {
            GameObject textObject;
            if (floatingTextPrefab != null)
            {
                textObject = Instantiate(floatingTextPrefab, position, Quaternion.identity);
            }
            else
            {
                textObject = new GameObject("FloatingCashText");
                textObject.transform.position = position;
                TextMesh mesh = textObject.AddComponent<TextMesh>();
                mesh.text = "+₹" + amount;
                mesh.fontSize = 48;
                mesh.color = Color.yellow;
                mesh.anchor = TextAnchor.MiddleCenter;
            }
            StartCoroutine(RiseAndFade(textObject));
        }

        private IEnumerator RiseAndFade(GameObject textObject)
        {
            float elapsed = 0f;
            while (elapsed < floatLifetime && textObject != null)
            {
                textObject.transform.position += Vector3.up * floatRiseSpeed * Time.deltaTime;
                if (Camera.main != null) textObject.transform.LookAt(Camera.main.transform);
                elapsed += Time.deltaTime;
                yield return null;
            }
            if (textObject != null) Destroy(textObject);
        }
    }
}
