using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack
{
    public class TankHUD : MonoBehaviour
    {
        [SerializeField] private GameObject _hudPrefab;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 10f, 0f);
        
        private Transform _hudCanvas;
        private Transform _hudInstance;

        private TextMeshProUGUI _nickName;
        private Image _hpBar;
        
        private Camera _mainCamera;
        private CanvasGroup _canvasGroup;

        private bool _isDie;

        public void Init(Tank tank, string nickName, TankHealth tankHealth)
        {
            if (tank.IsMine)
            {
                this.enabled = false;
                return;
            }
            
            // TankHealth 이벤트 구독
            BindingEvents(tank, tankHealth);
            
            // Canvas 연결
            _hudCanvas = GameObject.Find("Canvas").transform;
            _mainCamera = Camera.main;
            // HUD 프리팹 생성
            _hudInstance = Instantiate(_hudPrefab, _hudCanvas).transform;
            _canvasGroup = _hudInstance.GetComponent<CanvasGroup>();
            _hudInstance.SetAsFirstSibling(); // 생성한 RemotePlayer HP 객체를 제일 위로 올린다.
            
            // UI 연결
            _hpBar = _hudInstance.Find("Base/Hpbar - FG").GetComponent<Image>();
            _nickName = _hudInstance.Find("Base/NickName").GetComponent<TextMeshProUGUI>();
            
            _nickName.text = nickName;
        }

        private void BindingEvents(Tank tank, TankHealth tankHealth)
        {
            tankHealth.OnTakeDamage += currHp =>
            {
                _hpBar.fillAmount = currHp / tank.TankData.maxHp;
            };
            
            tankHealth.OnDie += () =>
            {
                _isDie = true;
                _canvasGroup.alpha = 0f;
            };
            tankHealth.OnRespawn += () =>
            {
                _isDie = false;
                _canvasGroup.alpha = 1f;
                _hpBar.fillAmount = 1f;
            };
        }

        private void LateUpdate()
        {
            if (_isDie) return;
            
            Vector3 tankPos = transform.position + _offset;

            if (IsInsideView(tankPos))
            {
                _canvasGroup.alpha = 1f;
                DrawHUD(tankPos);
            }
            else
            {
                _canvasGroup.alpha = 0f;
            }
        }

        private void DrawHUD(Vector3 pos)
        {
            // 탱크의 월드좌표를 스크린 좌표로 변환
            Vector3 screenPos = _mainCamera.WorldToScreenPoint(pos);
            _hudInstance.position = screenPos;            
        }
        
        // 카메라 시야에 있는 탱크인지 여부를 확인
        private bool IsInsideView(Vector3 pos)
        {
            Vector3 viewPortPos = _mainCamera.WorldToViewportPoint(pos); // (0, 0) ~ (1, 1)

            return viewPortPos.z > 0
                   && viewPortPos.x > 0.01f
                   && viewPortPos.x < 0.99f
                   && viewPortPos.y > 0.01f
                   && viewPortPos.y < 0.99f;
        }

        private void OnDestroy()
        {
            if (_hudInstance != null)
            {
                Destroy(_hudInstance.gameObject);
            }
        }
    }
}
