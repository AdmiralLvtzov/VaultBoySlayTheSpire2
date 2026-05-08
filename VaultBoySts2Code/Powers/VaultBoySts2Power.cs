using BaseLib.Abstracts;
using BaseLib.Extensions;
using VaultBoySts2.VaultBoySts2Code.Extensions;
using Godot;

namespace VaultBoySts2.VaultBoySts2Code.Powers;

public abstract class VaultBoySts2Power : CustomPowerModel
{
    //Loads from VaultBoySts2/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}

// The code comes from the template and has not been modified or called anywhere.