using BepInEx.Unity.IL2CPP.Utils.Collections;
using GameCore;
using Nebula;
using Nebula.Behavior;
using Nebula.Game;
using Nebula.Modules;
using Nebula.Modules.ScriptComponents;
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

public class SusideWisher : DefinedSingleAbilityRoleTemplate<SusideWisher.Ability>, DefinedRole, HasCitation
{
    private SusideWisher() : base("susidewisher", Virial.Color.ImpostorColor, RoleCategory.ImpostorRole, NebulaTeams.ImpostorTeam, [SusideCooldownOption])
    {
    }
    public override Ability CreateAbility(Player player, int[] arguments) => new Ability(player, arguments.Length >= 1 ? arguments[0] == 1 : false);

    static private FloatConfiguration SusideCooldownOption = NebulaAPI.Configurations.Configuration("options.role.susidewisher.SuicideCooldown", (2.5f, 120f, 2.5f), 10f, FloatConfigurationDecorator.Second);
    Citation? HasCitation.Citation { get { return Nebula.Roles.Citations.SuperNewRoles; } }
    
    static internal Image IconImage = NebulaAPI.AddonAsset.GetResource("RoleIcon/SuicideWisherIcon.png")!.AsImage(100f)!;
    Image? DefinedAssignable.IconImage => IconImage;
    AbilityAssignmentStatus DefinedRole.AssignmentStatus => AbilityAssignmentStatus.KillersSide;
    static public readonly SusideWisher MyRole = new();
    public class Ability : AbstractPlayerUsurpableAbility, IPlayerAbility
    {
        static Image buttonImage = NebulaAPI.AddonAsset.GetResource("SusideWisherButton.png")!.AsImage(115f);

        //役職
        int[] IPlayerAbility.AbilityArguments => [IsUsurped ? 1 : 0];
        public Ability(Player player, bool isUsurped) : base(player, isUsurped)
        {
            if (AmOwner)
            {
                var susidewisherButton = NebulaAPI.Modules.AbilityButton(this, MyPlayer, Virial.Compat.VirtualKeyInput.Ability, SusideCooldownOption, "susidewisher", buttonImage);
                susidewisherButton.OnClick = _ =>
                {
                    MyPlayer.Suicide(Nebula.Player.PlayerState.Suicide, Nebula.Game.Statistics.EventDetail.Kill, KillParameter.NormalKill);
                    susidewisherButton.StartCoolDown();
                };
            }
        }
    }
}