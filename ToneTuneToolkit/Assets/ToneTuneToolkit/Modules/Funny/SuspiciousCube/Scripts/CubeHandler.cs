using System.Collections;
using System.Collections.Generic;
using ToneTuneToolkit.Funny;
using UnityEngine;

public class CubeHandler : MonoBehaviour
{
  private SuspiciousCubeController scc;
  private SpriteRenderer srQR;
  private bool isShowQR = false;

  // ==================================================

  private void Start() => Init();
  private void OnMouseDown()
  {
    ShowQR();
  }

  // ==================================================

  private void Init()
  {
    scc = GetComponent<SuspiciousCubeController>();
    srQR = transform.GetChild(0).GetComponent<SpriteRenderer>();
  }

  // ==================================================

  private void ShowQR()
  {
    if (isShowQR) { return; }

    StopAllCoroutines();
    StartCoroutine(ShowQRCoroutine());
  }

  private IEnumerator ShowQRCoroutine()
  {
    isShowQR = true;

    scc.SwitchRotate(false);
    yield return new WaitForSeconds(1f);

    srQR.enabled = true;
    yield return new WaitForSeconds(5f);
    srQR.enabled = false;

    yield return new WaitForSeconds(1f);
    scc.SwitchRotate(true);

    isShowQR = false;
  }
}