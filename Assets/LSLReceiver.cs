using UnityEngine;
using LSL;
using LSL4Unity.Utils;
using System.Collections;

public class LSL4UnityReceiverRowCol : MonoBehaviour
{
    [Header("OpenViBE LSL Marker Stream Names")]
    public string RowMarkerStreamName = "OV_RowMarkers";
    public string ColMarkerStreamName = "OV_ColMarkers";

    private ContinuousResolver rowResolver, colResolver;
    private StreamInlet rowInlet, colInlet;

    private string[] rowSample = new string[1];
    private string[] colSample = new string[1];

    void Awake()
    {
        if (string.IsNullOrEmpty(RowMarkerStreamName) || string.IsNullOrEmpty(ColMarkerStreamName))
        {
            Debug.LogError("RowMarkerStreamName / ColMarkerStreamName 을(를) 지정하세요.");
            enabled = false; return;
        }

        // name 필터로 marker 스트림 찾기
        rowResolver = new ContinuousResolver("name", RowMarkerStreamName);
        colResolver = new ContinuousResolver("name", ColMarkerStreamName);

        StartCoroutine(ResolveRow());
        StartCoroutine(ResolveCol());
    }

    IEnumerator ResolveRow()
    {
        var results = rowResolver.results();
        while (results.Length == 0) { yield return new WaitForSeconds(0.1f); results = rowResolver.results(); }

        rowInlet = new StreamInlet(results[0]);   // marker는 variable-rate/string 타입
        Debug.Log($"Row Marker connected: {results[0].name()} | type:{results[0].type()} | chans:{results[0].channel_count()}");
    }

    IEnumerator ResolveCol()
    {
        var results = colResolver.results();
        while (results.Length == 0) { yield return new WaitForSeconds(0.1f); results = colResolver.results(); }

        colInlet = new StreamInlet(results[0]);
        Debug.Log($"Col Marker connected: {results[0].name()} | type:{results[0].type()} | chans:{results[0].channel_count()}");
    }

    void Update()
    {
        // marker는 string으로 pull
        if (rowInlet != null)
        {
            double ts = rowInlet.pull_sample(rowSample, 0.0);
            if (ts > 0) Debug.Log($"Row Marker: {rowSample[0]} @ {ts:0.000}");
        }

        if (colInlet != null)
        {
            double ts = colInlet.pull_sample(colSample, 0.0);
            if (ts > 0) Debug.Log($"Col Marker: {colSample[0]} @ {ts:0.000}");
        }

        int row = int.Parse(rowSample[0]) - 33024;
        int col = int.Parse(colSample[0]) - 33028;

        int result_index = (row - 1) * 4 + col;
    }
}
