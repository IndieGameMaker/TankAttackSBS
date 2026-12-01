using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack
{
    public class TankHUD : MonoBehaviour
    {
        [SerializeField] private GameObject _hudPrefab;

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
    }
}
