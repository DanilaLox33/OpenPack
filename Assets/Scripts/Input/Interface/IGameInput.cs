using UnityEngine;

public interface IGameInput
{ 
    public Vector3 MousePosition { get; }
    public void Enable();
    public void Disable();
}
