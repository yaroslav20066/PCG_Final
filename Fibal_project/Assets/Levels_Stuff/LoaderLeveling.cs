using UnityEngine;

public class LoaderLeveling : MonoBehaviour {
    void Start() {
        if (PN_generate.Instance != null) {
            PN_generate.Instance.gameObject.SetActive(true);
        }
    }
}
