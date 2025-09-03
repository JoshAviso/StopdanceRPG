using UnityEngine;

public class BillboardScript : MonoBehaviour
{ void LateUpdate(){ transform.LookAt(Camera.main.transform); transform.Rotate(0.0f, 180.0f, 0.0f); } }
