
using UnityEngine;
using UnityEngine.UI;

public class Congrats : MonoBehaviour {

	public Text textView;
	public ParticleSystem levelParticles;
	public string[] subLevel;
	public string[] onLevel;

	public void OnLevel() {
		textView.text = onLevel[Random.Range(0, onLevel.Length)];
		textView.GetComponent<Animator>().SetTrigger("Show!");
		levelParticles.Play();
	}
	
	public void OnSubLevel() {
		textView.text = subLevel[Random.Range(0, subLevel.Length)];
		textView.GetComponent<Animator>().SetTrigger("Show");
	}

	public void DecreaseScore(int score) {
		textView.text = score + " points!";
		textView.GetComponent<Animator>().SetTrigger("Show!");
	}
}
