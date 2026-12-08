using System.Collections.Generic;
using UnityEngine;

public class LootProp : MonoBehaviour
{
	public int lootValue;

	[SerializeField] protected AudioClip collectClip;
	[SerializeField] protected AudioClip collisionClip;
	[SerializeField] GameObject seeThroughGO;
	protected bool collected;

	public static List<LootProp> allGems = new();

	void OnEnable() => allGems.Add(this);

	void OnDisable()
	{
		if (allGems.Contains(this))
		{ allGems.Remove(this); }
	}

	void OnDestroy()
	{
		if (allGems.Contains(this))
		{ allGems.Remove(this); }
	}

	public void SetSeeThrough(bool visible) => seeThroughGO.SetActive(visible);

	protected virtual void OnCollisionEnter(Collision collision)
	{
		if (collected) { return; }
		if (collision.gameObject.CompareTag("Player"))
		{
			PlayerStats.ChangeMoney(lootValue);
			SFXManager.PlayClip(collectClip, volume: 0.75f, transform.position, Random.Range(-.05f, .075f));
			collected = true;
			Destroy(gameObject);
			return;
		}

		if (collision.impulse.sqrMagnitude >= .5f)
		{
			Vector3 pos = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
			AudioCueManager.PlayCollisionSound(collisionClip, pos, collision.impulse.magnitude);
		}
	}
}