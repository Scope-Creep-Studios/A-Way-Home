using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Character))]
public class PlatformAbility : MonoBehaviour
{
    [SerializeField] private Keybinds _keys;
    [SerializeField] private float _lifetime = 3f;
    [Tooltip("Add the girl's layer here so she cant be trapped inside the platform.")]
    [SerializeField] private LayerMask _blockedby;
    [SerializeField] private GameObject _spiritPlatformUI;
    [SerializeField] private float _Level;
    [SerializeField] private float _nudgeStep = 0.05f;

    public event Action Ended;

    private Character _character;
    private PlatformerController _controller;
    private float _timeLeft;

    private SpriteRenderer _platformTimerSprite;

    public Vector2 PlatformSize => Vector2.Scale(_character.PlatformCollider.size, transform.lossyScale);
    public Vector2 PlatformOffset => Vector2.Scale(_character.PlatformCollider.offset, transform.lossyScale);

    private void Awake()
    {
        _character = GetComponent<Character>();
        _controller = GetComponent<PlatformerController>();
        _platformTimerSprite = _spiritPlatformUI.GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (_character.State == CharState.Controlled)
        {
            if (InputBlocker.Blocked) return;
            bool clicked = Input.GetKeyDown(_keys.BecomePlatform);
            bool secondJump = Input.GetKeyDown(_keys.Jump) && !_controller.CanJumpNow;
            if ((clicked || secondJump) && TryFindRoomAt(transform.position, out Vector2 spot))
            {
                BecomePlatformAt(spot);
            }
        }
        else if (_character.State == CharState.Platform)
        {
            if(_Level == 1)
            {
                _spiritPlatformUI.transform.localScale = new Vector3(_timeLeft,0.3f,1f);
                _spiritPlatformUI.transform.localPosition = new Vector3((_timeLeft * 0.5f) - 6.42f, 5.73f, 0.5f);
                _platformTimerSprite.color = new Color(6f / _timeLeft - 1f,0f + _timeLeft / 6f, 0.0f);
                _timeLeft -= Time.deltaTime;
                if(_timeLeft >= 1.19f && _timeLeft <=1.2f )
                {
                    AudioController.Instance.ForcePlay(SoundCategory.Ghost,3);
                }
                if (_timeLeft <= 0f) EndPlatform();
            }
            else
            {
                _spiritPlatformUI.transform.localScale = new Vector3(_timeLeft * 2f,0.3f,1f);
                _spiritPlatformUI.transform.localPosition = new Vector3(_timeLeft - 6.42f, 5.73f, 0.5f);
                _platformTimerSprite.color = new Color(3f / _timeLeft - 1f,0f + _timeLeft / 3f, 0.0f);
                _timeLeft -= Time.deltaTime;
                if(_timeLeft >= 1.19f && _timeLeft <=1.2f )
                {
                    AudioController.Instance.ForcePlay(SoundCategory.Ghost,3);
                }
                if (_timeLeft <= 0f) EndPlatform();
            }

        }
    }

    public void EndPlatform()
    {
        if (_character.State != CharState.Platform) return;
        if(_Level == 1)
        {
            _spiritPlatformUI.transform.localScale = new Vector3(_lifetime,0.3f,1f);
            _spiritPlatformUI.transform.localPosition = new Vector3(_lifetime * 0.5f - 6.42f, 5.73f, 0.5f);
            _platformTimerSprite.color = new Color(1.0f, 1.0f, 1.0f);
        }
        else
        {
            _spiritPlatformUI.transform.localScale = new Vector3(_lifetime * 2,0.3f,1f);
            _spiritPlatformUI.transform.localPosition = new Vector3(_lifetime - 6.42f, 5.73f, 0.5f);
            _platformTimerSprite.color = new Color(1.0f, 1.0f, 1.0f);
        }


        if (Ended != null) Ended.Invoke();
        else _character.Enter(CharState.Following);
    }

    public void BecomePlatformAt(Vector2 spot, int facing = 0)
    {
        _character.SetPlatformFacing(facing != 0 ? facing : _controller.Facing);
        if (spot != (Vector2)transform.position) _controller.Teleport(spot);
        AudioController.Instance.ForcePlay(SoundCategory.Ghost,2);
        _timeLeft = _lifetime;
        _character.Enter(CharState.Platform);
    }

    public bool TryFindRoomAt(Vector2 origin, out Vector2 spot)
    {
        BoxCollider2D box = _character.PlatformCollider;
        Vector2 size = Vector2.Scale(box.size, transform.lossyScale);
        Vector2 offset = Vector2.Scale(box.offset, transform.lossyScale);
        float maxNudge = size.x * 0.5f;
        float step = Mathf.Max(_nudgeStep, 0.01f);

        for (float d = 0f; d <= maxNudge; d += step)
        {
            if (Fits(origin + Vector2.right * d, offset, size))
            {
                spot = origin + Vector2.right * d;
                return true;
            }
            if (d > 0f && Fits(origin + Vector2.left * d, offset, size))
            {
                spot = origin + Vector2.left * d;
                return true;
            }
        }

        spot = origin;
        return false;
    }

    private bool Fits(Vector2 position, Vector2 offset, Vector2 size)
    {
        return Physics2D.OverlapBox(position + offset, size, 0f, _blockedby) == null;
    }

    private void OnDrawGizmosSelected()
    {
        if (_character == null) _character = GetComponent<Character>();
        BoxCollider2D box = _character.PlatformCollider;
        if (box == null) return;

        Vector2 size = Vector2.Scale(box.size, transform.lossyScale);
        Vector2 offset = Vector2.Scale(box.offset, transform.lossyScale);
        Vector2 here = transform.position;

        bool fitsHere = Fits(here, offset, size);
        Gizmos.color = fitsHere ? Color.green : Color.red;
        Gizmos.DrawWireCube(here + offset, size);

        if (!fitsHere && TryFindRoomAt(here, out Vector2 spot))
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(spot + offset, size);
        }
    }
}
