using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour {
	protected static T instance;
	protected static bool instantiated;
	public static T Instance {
		get {
			if (instance == null) {
				instance = FindObjectOfType<T>();
				if (instance == null) {
#if UNITY_EDITOR
					instantiated = true;
					instance = GameObject.CreatePrimitive(PrimitiveType.Cube).AddComponent<T>();
					instance.transform.position = Vector3.zero;
					instance.GetComponent<MeshRenderer>().enabled = false;
#else
                    Debug.LogError("An instance of " + typeof(T) +
                       " is needed in the scene, but there is none.");
#endif
				}
			}
			return instance;
		}
	}

	public static bool IsInstantiated() {
		return instantiated;
	}
}
