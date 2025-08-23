using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PerfilJugador
{
    public int colect;

    public float posX;
    public float posY;
    public float posZ;

    public int llaves;
    public List<string> itemsDestruidos = new List<string>();
    public int nivel;
    public PerfilJugador()
    {
        posX = GameManager.Instance.posX;
        posY = GameManager.Instance.posY;
        posZ = GameManager.Instance.posZ;
        itemsDestruidos = GameManager.Instance.itemsDestruidos;
        llaves = GameManager.Instance.llaves;
        nivel = GameManager.Instance.nivel;
    }
}
