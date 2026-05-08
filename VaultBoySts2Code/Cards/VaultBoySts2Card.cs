using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using VaultBoySts2.VaultBoySts2Code.Character;
using VaultBoySts2.VaultBoySts2Code.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace VaultBoySts2.VaultBoySts2Code.Cards;

[Pool(typeof(VaultBoySts2CardPool))]
public abstract class VaultBoySts2Card(int cost,CardType type,CardRarity rarity,TargetType target):ConstructedCardModel(cost,type,rarity,target) {
    
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190
    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    // The code here has been adjusted accordingly by Chat-GPT.
    
    public override string CustomPortraitPath=>$"{GetType().Name}.png".BigCardImagePath();
    public override string PortraitPath=>$"{GetType().Name}.png".CardImagePath();
    public override string BetaPortraitPath=>$"beta/{GetType().Name}.png".CardImagePath();
    
}