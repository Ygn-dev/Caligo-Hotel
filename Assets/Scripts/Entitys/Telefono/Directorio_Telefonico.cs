using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Directorio_Telefonico", menuName = "Scriptable Objects/Directorio_Telefonico")]
public class Directorio_Telefonico : ScriptableObject
{
    [System.Serializable]
    public class Contacto
    {
        public string numero;
        public string dialogueID;
        public float zoomCamara;
    }

    public List<Contacto> contactos;
    public Contacto numeroEquivocado;
}
