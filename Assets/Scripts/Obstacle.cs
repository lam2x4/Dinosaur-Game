using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float leftBoundary = -10f;
    public float hoverHeight = 1f;        // Độ cao lơ lửng
    public float hoverSpeed = 2f;         // Tốc độ lơ lửng lên xuống
    public float pulseSpeed = 1f;         // Tốc độ thay đổi kích thước
    public float pulseAmount = 0.2f;      // Biên độ thay đổi kích thước
    public float dashSpeed = 5f;          // Tốc độ phóng tới
    public float dashInterval = 4f;       // Khoảng thời gian giữa các lần phóng
    public float dashChance = 0.25f;      // Xác suất phóng (25%)
    public float hoverCheckInterval = 5f; // Khoảng thời gian kiểm tra uốn lượn (giây)
    public float hoverChance = 0.3f;      // Xác suất kích hoạt uốn lượn (30%)
    public float hoverDuration = 3f;      // Thời gian uốn lượn khi kích hoạt (giây)

    private Vector3 startPosition;        // Vị trí bắt đầu
    private float dashTimer;              // Đếm thời gian cho lần phóng
    private float timeOffset;             // Offset thời gian để các obstacle khác nhau
    private bool isHovering = false;      // Trạng thái uốn lượn
    private float hoverTimer;             // Đếm thời gian để kiểm tra uốn lượn
    private float hoverDurationTimer;     // Đếm thời gian uốn lượn khi kích hoạt

    void Start()
    {
        startPosition = transform.position;
        dashTimer = Random.Range(0f, dashInterval);
        hoverTimer = Random.Range(0f, hoverCheckInterval); // Offset ban đầu để không đồng bộ
        timeOffset = Random.value * 6.28f; // Offset ngẫu nhiên cho sóng sin
    }

    void Update()
    {
        MoverObstacle();
        HandleHoverState();
        HoverAndPulse();
        HandleDash();
    }

    private void MoverObstacle()
    {
        if (GameManager.instance != null)
        {
            transform.position += Vector3.left * GameManager.instance.GetGameSpeed() * Time.deltaTime;
            if (transform.position.x < leftBoundary)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.LogWarning("GameManager.instance is null!");
        }
    }

    private void HandleHoverState()
    {
        // Giảm timer kiểm tra
        hoverTimer -= Time.deltaTime;

        // Nếu đang uốn lượn, đếm thời gian uốn lượn
        if (isHovering)
        {
            hoverDurationTimer -= Time.deltaTime;
            if (hoverDurationTimer <= 0f)
            {
                isHovering = false; // Dừng uốn lượn khi hết thời gian
            }
        }

        // Kiểm tra xem có nên bắt đầu uốn lượn không
        if (hoverTimer <= 0f && !isHovering)
        {
            if (Random.value <= hoverChance)
            {
                isHovering = true;
                hoverDurationTimer = hoverDuration; // Bắt đầu uốn lượn trong thời gian hoverDuration
            }
            hoverTimer = hoverCheckInterval; // Reset timer kiểm tra
        }
    }

    private void HoverAndPulse()
    {
        // Chỉ uốn lượn nếu đang ở trạng thái isHovering
        if (isHovering)
        {
            float hoverOffset = Mathf.Sin(Time.time * hoverSpeed + timeOffset) * hoverHeight;
            Vector3 newPosition = startPosition + Vector3.up * hoverOffset;
            newPosition.x = transform.position.x; // Giữ vị trí x hiện tại
            transform.position = newPosition;
        }

        // Hiệu ứng pulse vẫn áp dụng liên tục
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed + timeOffset) * pulseAmount;
        transform.localScale = new Vector3(pulse, pulse, 1f);
    }

    private void HandleDash()
    {
        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0f)
        {
            if (Random.value <= dashChance)
            {
                StartCoroutine(DashRoutine());
            }
            dashTimer = dashInterval;
        }
    }

    private System.Collections.IEnumerator DashRoutine()
    {
        float originalX = transform.position.x;
        float dashDistance = 2f; // Khoảng cách phóng tới

        // Phóng tới
        float dashTime = 0f;
        while (dashTime < 0.3f) // Thời gian phóng tới: 0.3 giây
        {
            dashTime += Time.deltaTime;
            float newX = Mathf.Lerp(originalX, originalX + dashDistance, dashTime / 0.3f);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            yield return null;
        }

        // Trở lại
        dashTime = 0f;
        while (dashTime < 0.3f) // Thời gian trở lại: 0.3 giây
        {
            dashTime += Time.deltaTime;
            float newX = Mathf.Lerp(originalX + dashDistance, originalX, dashTime / 0.3f);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            yield return null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
        else if (GameManager.instance == null)
        {
            Debug.LogWarning("GameManager.instance is null in OnTriggerEnter2D!");
        }
    }
}