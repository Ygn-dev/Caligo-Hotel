using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
public class Telefono_Rueda_UI : MonoBehaviour
{
    [System.Serializable]
    public class Contacto
    {
        public string numero;
        public string dialogueID;
        public float zoomCamara;
    }

    public UIAnimatePanel panelUI;
    public TMP_Text textoMarcado;
    public RuedaTelefonoGiro ruedaTelefonoGiro;
    public InputActionAsset inputActions;
    public List<Contacto> directorio;
    public Contacto numeroEquivocado;

    private InputAction mover;
    private bool abierto;

    void Awake()
    {
        mover = inputActions.FindActionMap("Gameplay").FindAction("Move");
    }
    void Update()
    {
        // La pausa reactiva Gameplay al reanudar
        if (abierto && mover.enabled) mover.Disable();
    }
    public void AbrirUI()
    {
        abierto = true;
        textoMarcado.text = "";
        mover.Disable();
        panelUI.Desplegar();
    }
    public void MarcarDigito(int digito)
    {
        if (!abierto || ruedaTelefonoGiro.girando) return;
        if (textoMarcado.text.Length >= 6) return;
        ruedaTelefonoGiro.giroRueda(digito);
        textoMarcado.text += digito.ToString();
        if (textoMarcado.text.Length == 6) StartCoroutine(Llamar());
    }
    public void BorrarDigito()
    {
        int largo = textoMarcado.text.Length;
        if (largo == 0 || largo >= 6) return;
        textoMarcado.text = textoMarcado.text.Substring(0, largo - 1);
    }
    public void LimpiarNumeroMarcado()
    {
        textoMarcado.text = "";
    }
    public void CerrarUI()
    {
        if (!abierto) return;
        StopAllCoroutines();
        abierto = false;
        mover.Enable();
        panelUI.Ocultar();
    }
    private IEnumerator Llamar()
    {
        // Aquí se puede agregar la lógica para realizar la llamada con el número marcado
        yield return new WaitUntil(() => !ruedaTelefonoGiro.girando);
        yield return new WaitForSeconds(0.5f);

        Contacto contacto = directorio.Find(c => c.numero == textoMarcado.text);
        if (contacto == null) contacto = numeroEquivocado;

        CerrarUI();

        if (!string.IsNullOrEmpty(contacto.dialogueID))
        {
            Dialogue_Manager.Instance.StartDialogue(contacto.dialogueID, contacto.zoomCamara);
        }
    }
}
