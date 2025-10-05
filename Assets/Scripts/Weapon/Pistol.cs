using UnityEngine;

namespace Bardent.Weapon
{
    [RequireComponent(typeof(AudioSource))]
    public class Pistol : MonoBehaviour, IWeapon
    {
        [SerializeField] private AudioClip shotSound;
        private void Awake()
        {
            
        }
        public void TriggerDown()
        {
            AudioManager.instance.PlaySFX(shotSound);
        }
    }
}
