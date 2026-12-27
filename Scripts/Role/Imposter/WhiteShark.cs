using AmongUs.GameOptions;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using GameCore;
using Nebula;
using Nebula.Behavior;
using Nebula.Game;
using Nebula.Modules;
using Nebula.Modules.ScriptComponents;
using Nebula.Utilities;
using Rewired.UI.ControlMapper;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Virial;
using Virial.Assignable;
using Virial.Attributes;
using Virial.Compat;
using Virial.Components;
using Virial.Configuration;
using Virial.Events.Game;
using Virial.Events.Game.Meeting;
using Virial.Events.Player;
using Virial.Game;
using Virial.Media;
using Virial.Text;
using static Nebula.Roles.Neutral.Superstar;
using Color = Virial.Color;
using Image = Virial.Media.Image;
using Vector2 = Virial.Compat.Vector2;
using Vector3 = Virial.Compat.Vector3;

public class WhiteShark : DefinedSingleAbilityRoleTemplate<WhiteShark.Ability>, DefinedRole, HasCitation, IAssignableDocument
{
    private WhiteShark() : base("whiteshark", Virial.Color.ImpostorColor, RoleCategory.ImpostorRole, NebulaTeams.ImpostorTeam, [KillCooldown, DeadTime])
    {
        base.ConfigurationHolder!.Illustration = NebulaAPI.AddonAsset.GetResource("RoleImage/WhiteShark.png")!.AsImage(115f);
    }
    Citation? HasCitation.Citation => Citations.TownOfHostPKO;
    bool IAssignableDocument.HasTips => true;
    bool IAssignableDocument.HasAbility => true;
    static Image SuicideImage = NebulaAPI.AddonAsset.GetResource("SusideWisherButton.png")!.AsImage(115f);
    IEnumerable<AssignableDocumentImage> IAssignableDocument.GetDocumentImages()
    {
        yield return new(SuicideImage, "role.whiteshark.ability.run");
    }
    static private FloatConfiguration DeadTime = NebulaAPI.Configurations.Configuration("options.role.whiteshark.deadtime", (0f, 120f, 1f), 3f, FloatConfigurationDecorator.Second);
    static private FloatConfiguration KillCooldown = NebulaAPI.Configurations.Configuration("options.role.whiteshark.killcooldown", (0f, 120f, 2.5f), 20f, FloatConfigurationDecorator.Second);
    public override Ability CreateAbility(Player player, int[] arguments) => new Ability(player, arguments.Length >= 1 ? arguments[0] == 1 : false);

    static internal Image IconImage = NebulaAPI.AddonAsset.GetResource("RoleIcon/WhiteSharkIcon.png")!.AsImage(100f)!;
    Image? DefinedAssignable.IconImage => IconImage;
    AbilityAssignmentStatus DefinedRole.AssignmentStatus => AbilityAssignmentStatus.KillersSide;
    static public readonly WhiteShark MyRole = new();
    public class Ability : AbstractPlayerUsurpableAbility, IPlayerAbility
    {
        static Image buttonImage = NebulaAPI.AddonAsset.GetResource("SusideWisherButton.png")!.AsImage(115f);

        //役職
        int[] IPlayerAbility.AbilityArguments => [IsUsurped ? 1 : 0];
        private ModAbilityButton? DeadButton;
        private bool any = false;
        private bool InVent = false;
        bool IPlayerAbility.HideKillButton => !(equipButton?.IsBroken ?? false);
        ModAbilityButton equipButton = null!;
        public Ability(Player player, bool isUsurped) : base(player, isUsurped)
        {
            if (AmOwner)
            {
                DeadButton = NebulaAPI.Modules.EffectButton(this, MyPlayer, Virial.Compat.VirtualKeyInput.Ability, 0.1f, DeadTime, "dead", buttonImage);
                DeadButton.OnEffectEnd = _ =>
                {
                    for (int i = 3; i > 0; i--)
                    {
                        if (true == false)
                        {
                            break;
                        }
                        any = true;
                        DeadButton.StartCoolDown();
                    }

                };
                DeadButton.OnUpdate = _ =>
                {
                    if (DeadButton.IsInCooldown == false && any)
                    {
                        if (DeadButton.IsInEffect == false)
                        {
                            MyPlayer.Suicide(Nebula.Player.PlayerState.Suicide, Nebula.Game.Statistics.EventDetail.Kill, KillParameter.NormalKill);
                        }
                        else
                        {
                            any = false;
                        }
                    }


                };
                //キルボタン
                var killButton = NebulaAPI.Modules.KillButton(this, MyPlayer, true, VirtualKeyInput.Kill, KillCooldown, "kill", ModAbilityButton.LabelType.Impostor, null, (player, button) =>
                {
                    MyPlayer.MurderPlayer(player, PlayerStates.Dead, EventDetails.Kill, KillParameter.NormalKill);
                    button.StartCoolDown();
                });
            }
        }
        private Vector2 OldPos = new Vector2(999f, 999f);
        private bool hasOldPos = false;
        [OnlyMyPlayer]
        void PlayerVentEnter(PlayerVentEnterEvent ev)
        {
            InVent = true;
        }

        [OnlyMyPlayer]
        void PlayerVentExit(PlayerVentExitEvent ev)
        {
            InVent = false;
        }

        [OnlyMyPlayer]
        void OnMeetingEnd(MeetingEndEvent ev)
        {
            InVent = false;
        }
        [Local]
        void OnUpdate(UpdateEvent ev)
        {
            if (!hasOldPos)
            {
                OldPos = MyPlayer.Position;
                hasOldPos = true;
                return;
            }
            if (Vector2.Distance(MyPlayer.Position, OldPos) > 0.01f || MyPlayer.IsDead || InVent)
            {
                DeadButton.InterruptEffect();
                DeadButton.StartEffect();
            }
            OldPos = MyPlayer.Position;
        }
    }
}