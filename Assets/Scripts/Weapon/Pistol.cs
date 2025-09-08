using UnityEngine;

namespace Bardent.Weapon
{
    [RequireComponent(typeof(AudioSource))]
    public class Pistol : MonoBehaviour, IWeapon
    {
        private AudioSource audioSource;
        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }
        public void TriggerDown()
        {
            audioSource.Play();
        }
    }
}
