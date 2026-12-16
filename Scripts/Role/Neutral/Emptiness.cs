using BepInEx.Unity.IL2CPP.Utils.Collections;
using GameCore;
using Nebula;
using Nebula.Behavior;
using Nebula.Game;
using Nebula.Modules;
using Nebula.Modules.ScriptComponents;
using Nebula.Roles;
using Nebula.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Virial;
using Virial.Assignable;
using Virial.Attributes;
using Virial.Compat;
using Virial.Configuration;
using Virial.Events.Game.Meeting;
using Virial.Events.Player;
using Virial.Game;
using Virial.Media;
using Virial.Text;
using Color = Virial.Color;
using Image = Virial.Media.Image;
using Vector2 = Virial.Compat.Vector2;
using Vector3 = Virial.Compat.Vector3;

public class Emptiness : DefinedSingleAbilityRoleTemplate<Emptiness.Ability>, DefinedRole, HasCitation
{
    
    public static Team MyTeam = new Team("teams.emptiness", new Virial.Color(50, 50, 50), TeamRevealType.OnlyMe);
    private Emptiness() : base("emptiness", MyTeam.Color, RoleCategory.NeutralRole, MyTeam, [])
    {
        base.ConfigurationHolder!.Illustration = NebulaAPI.AddonAsset.GetResource("RoleImage/Emptiness.png")!.AsImage(115f);
    }
    public override Ability CreateAbility(Player player, int[] arguments) => new Ability(player, arguments.Length >= 1 ? arguments[0] == 1 : false);
    //クレジットの実装
    Citation? HasCitation.Citation => Citations.TownOfHostK;
    static internal Image IconImage = NebulaAPI.AddonAsset.GetResource("RoleIcon/EmptinessIcon.png")!.AsImage(100f)!;
    Image? DefinedAssignable.IconImage => IconImage;
    AbilityAssignmentStatus DefinedRole.AssignmentStatus => AbilityAssignmentStatus.CannotLoad;
    static public readonly Emptiness MyRole = new();
    public class Ability : AbstractPlayerUsurpableAbility, IPlayerAbility
    {
        static Image buttonImage = NebulaAPI.AddonAsset.GetResource("Button.png")!.AsImage(115f);
        int[] IPlayerAbility.AbilityArguments => [IsUsurped ? 1 : 0];
        public Ability(Player player, bool isUsurped) : base(player, isUsurped)
        {
            if (AmOwner)
            {
                var EmptinessButton = NebulaAPI.Modules.AbilityButton(this, MyPlayer, Virial.Compat.VirtualKeyInput.Ability, 0f, "emptiness", buttonImage);
                EmptinessButton.Visibility = _ => false;
            }
        }
    }
}