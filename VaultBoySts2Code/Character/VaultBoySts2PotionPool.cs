using BaseLib.Abstracts;
using VaultBoySts2.VaultBoySts2Code.Extensions;
using Godot;

namespace VaultBoySts2.VaultBoySts2Code.Character;

public class VaultBoySts2PotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => VaultBoySts2.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}

// The code comes from the template and has not been modified or called anywhere.