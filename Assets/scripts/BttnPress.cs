using UnityEngine;
public class ButtonFuntions : MonoBehaviour {
    public GameObject[] Pages;
    public void ToggleOnOff() {
        gameObject.SetActive(!gameObject.activeSelf);
    }
    public void DesablePages() {
        foreach (GameObject page in Pages) {
            page.SetActive(false);
        }
    }
}
