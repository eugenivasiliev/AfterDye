using UnityEngine;

public interface IColourable
{
    public Renderer Renderer { get; }
    public void SetColour(int colourIndex)
    {
        Color? nullableColour = DataBase.Instance.Colours[colourIndex];
        if(nullableColour is Color colour) Renderer.material.SetColor("_Color", colour);
    }
    public void SetColourFrom(IColourable other)
    {
        if(!other.GetCurrentColourIndex(out int colourIndex)) return;
        this.SetColour(colourIndex);
    }
    public Color currentColour => Renderer.material.GetColor("_Color");
    public bool GetCurrentColourIndex(out int colourIndex) => DataBase.Instance.Colours.GetColourIndex(currentColour, out colourIndex);

    /// <summary>
    /// Compares two IColourables
    /// </summary>
    /// <returns><b>null</b> if cannot compare. <b>1</b> if equal, <b>-1</b> if opposite, <b>0</b> otherwise.</returns>
    public static int? CompareColour(GameObject a, GameObject b)
    {
        if(!a.TryGetComponent<IColourable>(out IColourable colourableA)) return null;
        if(!b.TryGetComponent<IColourable>(out IColourable colourableB)) return null;

        if(!colourableA.GetCurrentColourIndex(out int colourIndexA) || !colourableB.GetCurrentColourIndex(out int colourIndexB))
            return null;

        if(colourIndexA == colourIndexB) return 1;
        if(colourIndexA == -colourIndexB) return -1;
        return 0;
    }
}
