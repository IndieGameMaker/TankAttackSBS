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

        public void Init(Tank tank, string nickName, TankHealth tankHealth)
        {
            if (tank.IsMine)
            {
                this.enabled = false;
                return;
            }
            
            // Canvas 연결
            _hudCanvas = GameObject.Find("Canvas").transform;
            _mainCamera = Camera.main;
            // HUD 프리팹 생성
            _hudInstance = Instantiate(_hudPrefab, _hudCanvas).transform;
        }

        private void LateUpdate()
        {
            Vector3 tankPos = transform.position + _offset;

            if (IsInsideView(tankPos))
            {
                _hudInstance.gameObject.SetActive(true);
                DrawHUD(tankPos);
            }
            else
            {
                _hudInstance.gameObject.SetActive(false);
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
    }
}
