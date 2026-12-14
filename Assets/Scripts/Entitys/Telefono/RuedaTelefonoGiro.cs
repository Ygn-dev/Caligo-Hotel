using UnityEngine;
using System.Collections;
public class RuedaTelefonoGiro : MonoBehaviour
{
    public GameObject ruedaTelefono;
    public float duracionIda = 0.4f;
    public float duracionVuelta = 0.6f;
    public float pausa = 0.1f;
    public AnimationCurve curvaGiro = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public bool girando { get; private set; }
    public void giroRueda(int digito)
    {
        if (girando) return;
        int posicion = digito == 0 ? 10 : digito;
        float objetivo = -(70f + (posicion - 1) * 28f);
        StartCoroutine(Girar(objetivo));
    }
    private IEnumerator Girar(float objetivo)
    {
        girando = true;
        yield return Animar(0f, objetivo, duracionIda);
        yield return new WaitForSecondsRealtime(pausa);
        yield return Animar(objetivo, 0f, duracionVuelta);
        girando = false;
    }
    private IEnumerator Animar(float desde, float hasta, float duracion)
    {
        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            float t = curvaGiro.Evaluate(Mathf.Clamp01(tiempo / duracion));
            float angulo = Mathf.LerpUnclamped(desde, hasta, t);
            ruedaTelefono.transform.localRotation = Quaternion.Euler(0f, 0f, angulo);
            yield return null;
        }
        ruedaTelefono.transform.localRotation = Quaternion.Euler(0f, 0f, hasta);
    }
}
