using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static UnityEditor.Experimental.GraphView.Port;

public class HorseStorage : MonoBehaviour, IInteractable
{
    [Header("Sacoche (small Animals, not Visibles)")]
    public int pouchCapacity = 4;
    public Transform pouchAnchor;

    [Header("Back (Big Animals, visibles)")]
    public Transform[] backSlots;

    private readonly List<AnimalBase> pouch = new List<AnimalBase>();
    private readonly List<AnimalBase> back = new List<AnimalBase>();

    bool HasRoomFor(AnimalBase a)
        => a.animalData.isLarge ? back.Count < backSlots.Length
                                : pouch.Count < pouchCapacity;

    public bool CanInteract(PlayerInteractor player)
        => player.Carry.HasCarried || pouch.Count > 0 || back.Count > 0;

    public string GetPrompt(PlayerInteractor player)
    {
        if (player.Carry.HasCarried)
        {
            AnimalBase a = player.Carry.Carried;
            if (!HasRoomFor(a)) return "Full";
            return a.animalData.isLarge ? "[E] Place on the horse" : "[E] Pack into the bag";
        }
        return "[E] Take back the animal";
    }

    public void Interact(PlayerInteractor player)
    {
        if (player.Carry.HasCarried) Store(player.Carry);
        else TakeOut(player.Carry);
    }


    void Store(PlayerCarry carry)
    {
        AnimalBase animal = carry.Carried;
        if (!HasRoomFor(animal)) return;

        carry.Release();

        if (animal.animalData.isLarge)
        {
            animal.AttachTo(backSlots[back.Count]);
            back.Add(animal);
        }
        else
        {
            animal.AttachTo(pouchAnchor != null ? pouchAnchor : transform);
            animal.SetVisible(false);
            pouch.Add(animal);
        }
    }

    void TakeOut(PlayerCarry carry)
    {
        List<AnimalBase> source = back.Count > 0 ? back : pouch;
        if (source.Count == 0) return;

        AnimalBase animal = source[source.Count - 1];
        source.RemoveAt(source.Count - 1);

        carry.Carry(animal);
    }
}