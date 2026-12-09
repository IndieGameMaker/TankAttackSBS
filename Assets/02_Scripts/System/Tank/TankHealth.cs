using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Random = UnityEngine.Random;
// Custom Properties
using Hashtable = ExitGames.Client.Photon.Hashtable;

namespace TankAttack
{
    public class TankHealth : MonoBehaviourPun, IDamageable
    {
        private TankData _tankData;
        private bool _isMine;
        private float _currHp;
        private Rigidbody _rb;
        
        private List<MeshRenderer> _renderers = new();

        // 피격 이벤트 선언
        public event Action<float> OnTakeDamage;  // _currHp
        public event Action OnDie;
        public event Action OnRespawn;
        
        public void Init(Tank tank)
        {
            _tankData = tank.TankData;
            _isMine   = tank.IsMine;
            _currHp = _tankData.maxHp;
            
            GetComponentsInChildren<MeshRenderer>(_renderers);
            _rb  = GetComponent<Rigidbody>();
            
            LoadHpProp();
        }
        
        // 커스텀 프로퍼티 HP 저장
        private void SaveHpProp(float hp)
        {
            if (!_isMine) return;

            Hashtable hash = new Hashtable()
            {
                { "HP", hp }
            };
            
            PhotonNetwork.LocalPlayer.SetCustomProperties(hash);
        }

        private void LoadHpProp()
        {
            if (photonView.Owner.CustomProperties.TryGetValue("HP", out var hp))
            {
                _currHp = (float)hp;
            }
            else
            {
                _currHp = _tankData.maxHp;
            }
        }

        [PunRPC]
        public void TakeDamage(float damage, int actorNumber)
        {
            Debug.Log($"피격: {damage}");
            _currHp -= damage;

            // 피격 이벤트 발생
            OnTakeDamage?.Invoke(_currHp);
            
            if (_isMine)
            {
                SaveHpProp(_currHp);
                UIManager.Instance.SetLocalPlayerHp(_currHp, _tankData.maxHp);
            }

            if (_currHp <= 0.0f)
            {
                Die(actorNumber);
            }
        }

        private void Die(int actorNumber)
        {
            // Debug.Log($"사망 : {actorNumber}");
            var attacker = PhotonNetwork.CurrentRoom.GetPlayer(actorNumber);
            string msg = $"[<color=#0000ff>{photonView.Owner.NickName}</color>]님이 " +
                         $"[<color=#ff0000>{attacker.NickName}</color>]에게 파괴되었습니다.";

            if (_isMine) GameManager.Instance.SendMessageByRPC(msg);
            
            OnDie?.Invoke();
            
            SetTankVisible(false);
            StartCoroutine(Respawn());
        }

        private IEnumerator Respawn()
        {
            yield return new WaitForSeconds(_tankData.respawnTime);
            // Hp 초기화
            _currHp = _tankData.maxHp;

            if (_isMine)
            {
                SaveHpProp(_currHp);
                
                // 불규칙적인 위치 계산
                Vector2 circle = Random.insideUnitCircle * 100f;
                
                // 위치 이동
                Vector3 pos = new Vector3(circle.x, 5.0f, circle.y);
                transform.position = pos;
                
                // 물리엔진의 속도 초기화
                _rb.position = new Vector3(circle.x, 5.0f, circle.y);
                _rb.linearVelocity = _rb.angularVelocity = Vector3.zero;
                
                UIManager.Instance.SetLocalPlayerHp(_currHp, _tankData.maxHp);
            }

            yield return new WaitForSeconds(2.0f);
            // Tank Visible 
            SetTankVisible(true);
            
            OnRespawn?.Invoke();
        }
        
        // 탱크의 랜더러를 활성화/비활성화 메서드
        private void SetTankVisible(bool visible)
        {
            foreach (var renderer in _renderers)
            {
                renderer.enabled = visible;
            }
        }

        private void OnDestroy()
        {
            SaveHpProp(_tankData.maxHp);
        }
    }
}
