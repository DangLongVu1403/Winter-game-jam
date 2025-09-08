using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class RecoilState
{
    public string stateName = "Idle";
    public float baseSpreadAngle = 4f;          // góc tản (degree)
    public float recoilIncreaseRate = 1.3f;     // tăng spread mỗi phát (degree)
    public float recoilTriggerDownDecayTime = 0.75f; // thời gian "chậm" hồi khi đang bắn (giá trị lớn = hồi chậm)
    public float recoilTriggerUpDecayTime = 0.1f;    // thời gian hồi khi thả cò (giá trị nhỏ = hồi nhanh)
}

[CreateAssetMenu(fileName = "WeaponConfigSO", menuName = "Weapon/WeaponConfigSO")]
public class WeaponConfigSO : ScriptableObject
{
    public float roundsPerMinute = 600f;
    public List<RecoilState> recoilStates = new List<RecoilState>();

    [Header("Recoil behavior")]
    public float recoilForce = 0.65f; // lực hất camera (độ lớn)
    public bool useRecoilPattern = false;
    public List<Vector2> recoilPattern = new List<Vector2>(); // mỗi Vector2 = (vertical, horizontal) recoil per shot
    public float recoilReturnSpeed = 8f; // càng lớn về vị trí ban đầu càng nhanh

    [Header("Weapon kickback (visual)")]
    public float weaponKickback = 0.06f; // đẩy nòng về sau (local Z)
    public float weaponKickReturnSpeed = 8f;

    [Header("Shooting")]
    public WeaponFireMode fireMode = WeaponFireMode.Automatic;
    public float bulletRange = 300f;
    public LayerMask hitMask = ~0;

    public enum WeaponFireMode { Automatic, Semi }
}
