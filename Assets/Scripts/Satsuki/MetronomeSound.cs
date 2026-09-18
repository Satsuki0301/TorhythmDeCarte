using UnityEngine;

/// <summary>
/// DSPを利用して、Updateよりも正確な時間設定でメトロノームを再生する
/// </summary>
public class MetronomeSound : MonoBehaviour
{
    //メトロノームのBPM
    [SerializeField] private float bpm = 120f;

    //メトロノーム起動時から一拍目までの遅延
    [SerializeField] private double startDelay = 0.1;

    //AudioSourceコンポーネント
    private AudioSource audioSource;

    //一拍当たりの間隔
    private double beatInterval;

    //次に音声を再生するDSPの時刻
    private double nextBeatTime;

    //メトロノームを現在再生中か
    private bool isPlaying;

    //何秒先の音までを予約するか
    private const double scheduleAheadTime = 0.2;

    /// <summary>
    /// コンポーネント取得
    /// BPMから一拍の間隔を計算する
    /// </summary>
    private void Awake()
    {
        //このスクリプトがアタッチされたオブジェクトのコンポーネントを取得
        audioSource = GetComponent<AudioSource>();

        //一拍の間隔を計算
        beatInterval = 60.0 / bpm;
    }

    /// <summary>
    /// DSPの時刻を利用して指定した時刻にメトロノームを再生
    /// </summary>
    private void Update()
    {
        //再生中ではないなら何もしない
        if (!isPlaying)
        {
            return;
        }

        //現在のオーディオ時間を取得
        double currentTime = AudioSettings.dspTime;

        //少し先までの音を事前に予約しておく
        //Updateがラグなどの原因で遅れたときにぴったりの秒数だと再生されないため
        while (nextBeatTime < currentTime + scheduleAheadTime)
        {
            //指定したDSP時刻にメトロノームを再生
            audioSource.PlayScheduled(nextBeatTime);

            //次の拍の時間を設定
            nextBeatTime += beatInterval;
        }
    }

    /// <summary>
    /// 外部からの呼び出しがあるためpublic
    /// 実行するとメトロノームを再生する
    /// </summary>
    public void StartMetronome()
    {
        //すでに再生中なら何もしない
        if (isPlaying)
        {
            return;
        }

        Debug.Log("メトロノーム開始");

        //フラグをtrueに変更
        isPlaying = true;

        //現在のDSP時間を基準に、最初の拍の時刻を設定
        nextBeatTime = AudioSettings.dspTime + startDelay;
    }

    /// <summary>
    /// 外部使用のためpublic
    /// メトロノームを停止する
    /// </summary>
    public void StopMetronome()
    {
        //再生中のフラグをfalseに変更
        isPlaying = false;

        //現在予約・再生されている音を停止する
        audioSource.Stop();

        //リズムカメラを再アクティブ化する際に古い時刻を使用しないようにリセットする
        nextBeatTime = 0;

        Debug.Log("メトロノーム停止");
    }

    /// <summary>
    /// このスクリプトがアタッチされたオブジェクトが
    /// 非アクティブになったらメトロノームを停止する
    /// </summary>
    private void OnDisable()
    {
        StopMetronome();
    }
}
