using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankAttack.Lobby
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _nickName;
        [SerializeField] private TMP_InputField _roomName;
        [SerializeField] private Button _loginButton;
        [SerializeField] private Button _createRoomButton;
    }
}
