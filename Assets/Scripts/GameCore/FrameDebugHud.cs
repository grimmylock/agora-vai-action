// 2026-12-06: the text of the frame debug view (FrameDebug.Readout), bottom left. Local screen only; nothing here is networked.
using TMPro;
using UnityEngine;

namespace GameCore
{
    public class FrameDebugHud : MonoBehaviour
    {
        TextMeshProUGUI _t;
        void Update()
        {
            if (!FrameDebug.On) { if (_t != null && _t.gameObject.activeSelf) _t.gameObject.SetActive(false); return; }
            if (_t == null)
            {
                var canvas = FindAnyObjectByType<Canvas>(); if (canvas == null) return;
                _t = UIBuildUtil.CreateText(canvas.transform, "FrameDebugText", new Vector2(0.01f, 0.02f), new Vector2(0.55f, 0.30f), "", 14, new Color(0.8f, 1f, 0.85f), TextAlignmentOptions.BottomLeft);
            }
            _t.gameObject.SetActive(true);
            var tg = FrameDebug.Target; var m = tg != null ? TacticalGridView.MarkerFor(tg) : null;
            _t.text = FrameDebug.Readout(m != null ? tg : null, m);
        }
    }
}
