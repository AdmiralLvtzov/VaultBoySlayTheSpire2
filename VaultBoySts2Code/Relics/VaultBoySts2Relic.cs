using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Models.RelicPools;
using VaultBoySts2.VaultBoySts2Code.Character;
using VaultBoySts2.VaultBoySts2Code.Extensions;

namespace VaultBoySts2.VaultBoySts2Code.Relics;

[Pool(typeof(IroncladRelicPool))]
public abstract class VaultBoySts2Relic : CustomRelicModel {
    
    // The code here has been adjusted accordingly by Chat-GPT.
    
    public override string PackedIconPath=>$"{GetType().Name}.webp".RelicImagePath();
    protected override string PackedIconOutlinePath=>PackedIconPath;
    protected override string BigIconPath=>$"{GetType().Name}.webp".BigRelicImagePath();
    
}