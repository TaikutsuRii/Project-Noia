using UnityEngine;

public interface Iinteractable
{
    //no public/ private modifier is allowed here.
    //Because interface members are public by defenition
    void Interact(GameObject interactor);
}
