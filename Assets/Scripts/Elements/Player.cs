using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    //public GameDriector gameDriector;
    public float moveSpeed = 5f;
    private Rigidbody _rb;
    private float horizontalInput;
    private Animator _animator;
    private bool isStart;
    private int currentLane = 1;
    public float laneSpeed = 5;
    private float laneDistance=2.3f;
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponentInChildren<Animator>();
    }
    // Yeni Input Sistemi buradan gelen veriyi okur
    public void OnMove(InputAction.CallbackContext context)
    {

        if (context.started)
        {
            Vector2 input = context.ReadValue<Vector2>();

            if (input.x > 0 && currentLane < 2) // SAÐ OK / D Tuþu
            {
                currentLane++;
            }
            else if (input.x < 0 && currentLane > 0) // SOL OK / A Tuþu
            {
                currentLane--;
            }
        }
    }

    public void starGame(InputAction.CallbackContext context)
    {
        if (!isStart && context.started)
        {
            isStart = true;
            _animator.SetTrigger("isRun");

            Debug.Log("Animasyon tetiklendi ve yarýþ baþladý!");
        }
    }

    private void FixedUpdate()
    {
        if (isStart)
        {
            // 1. ADIM: ÝLERÝ GÝTME HESABI
            // Her karede karakterin gitmesi gereken yeni Z pozisyonunu buluyoruz.
            float newZ = _rb.position.z + (moveSpeed * Time.fixedDeltaTime);

            // 2. ADIM: ÞERÝT (SAÐ-SOL) HESABI
            // Hangi þeritte olmamýz gerektiðini hesaplýyoruz.
            float targetX = (currentLane - 1) * laneDistance;

            // Lerp kullanarak mevcut X'ten hedef X'e yumuþakça geçiyoruz.
            float newX = Mathf.Lerp(_rb.position.x, targetX, Time.fixedDeltaTime * laneSpeed);

            // 3. ADIM: HAREKETÝ UYGULA
            // MovePosition kullanarak karakteri yeni hesaplanan noktaya taþýyoruz.
            // Y ekseninde rb.position.y kullanarak yer çekiminin düþüþ etkisini koruyoruz.
            _rb.MovePosition(new Vector3(newX, _rb.position.y, newZ));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("nextStep"))
        {
            //buraya nasýl yacacýmm onu yapdým ama 
            GameDriector.Instance.nextStep();
        }
        if (other.CompareTag("Gold"))
        {
            other.gameObject.SetActive(false);
            GameDriector.Instance.collectableGoldGD();

        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Train"))
        {
            Die();
        }
    }

    private void Die()
    {
        moveSpeed = 0;
        laneSpeed = 0;
        _animator.SetBool("isDead", true);
    }

    void Update()
    {

    }
}