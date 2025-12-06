using UnityEngine;
using System.Threading.Tasks;
using Photon.Pun;
using System.Threading;

public class EscapeZone : MonoBehaviour
{
    private CancellationTokenSource cancellationTokenSource;

    public double escapeTime = 5;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag.Equals("Player"))
        {
            PhotonView photonView = other.GetComponent<PhotonView>();
            
            if (photonView is not null && photonView.IsMine)
            {
                cancellationTokenSource = new CancellationTokenSource();
                WaitEscapeTimeAsync(cancellationTokenSource.Token).ContinueWith(task =>
                {
                    if (task.IsCanceled)
                    {
                        Debug.Log("5초 대기가 취소되었습니다.");
                    }
                    else
                    {
                        Debug.Log("5초 대기 완료");
                        NetworkManager.Instance.LeaveRoom();
                        UIManager.Instance.SetCursorForUI(true);
                    }
                }, TaskScheduler.FromCurrentSynchronizationContext()); // Unity의 메인 스레드에서 실행
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CancelWaiting();
    }

    public async Task WaitEscapeTimeAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(8000, cancellationToken);
        }
        catch (TaskCanceledException)
        {
            // Task가 취소되었을 때의 처리
        }
    }

    // Task 취소
    public void CancelWaiting()
    {
        if (cancellationTokenSource != null)
        {
            cancellationTokenSource.Cancel(); // 대기 중인 Task를 취소
        }
    }
}
