using UnityEngine;

public class DataBase : Singleton<DataBase>
{
    [SerializeField] private ColoursDB colours;
    public ColoursDB Colours => colours;
}
