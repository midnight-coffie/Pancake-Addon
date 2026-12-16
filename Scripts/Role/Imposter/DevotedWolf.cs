using BepInEx.Unity.IL2CPP.Utils.Collections;
using GameCore;
using Nebula;
using Nebula.Behavior;
using Nebula.Game;
using Nebula.Game.Statistics;
using Nebula.Modules;
using Nebula.Modules.ScriptComponents;
using Nebula.Player;
using Nebula.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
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
using static Nebula.Modules.MetaWidgetOld;
using static Nebula.Roles.Impostor.BountyHunter;
using static Rewired.Glyphs.UnityUI.UnityUITextMeshProGlyphHelper.Tag;
using Color = Virial.Color;
using Image = Virial.Media.Image;
using Vector2 = Virial.Compat.Vector2;
using Vector3 = Virial.Compat.Vector3;
using static Nebula.Roles.Impostor.BountyHunter;


public class DevotedWolf : DefinedSingleAbilityRoleTemplate<DevotedWolf.Ability>, DefinedRole, IAssignableDocument
{
    private DevotedWolf() : base("devotedwolf", Virial.Color.ImpostorColor, RoleCategory.ImpostorRole, NebulaTeams.ImpostorTeam, [DevotedWolfKillCooldown, DevotedWolfReduceKillCooldown])
    {
        base.ConfigurationHolder!.Illustration = NebulaAPI.AddonAsset.GetResource("RoleImage/DevotedWolf.png")!.AsImage(115f);
    }
    //能力ドキュメント
    static Image KillImage = NebulaAPI.AddonAsset.GetResource("MeltFindButton.png")!.AsImage(115f);
    bool IAssignableDocument.HasTips => true;
    bool IAssignableDocument.HasAbility => true;
    IEnumerable<AssignableDocumentImage> IAssignableDocument.GetDocumentImages()
    {
        yield return new(KillImage, "role.devotedwolf.ability.kill");
    }

    static private FloatConfiguration DevotedWolfKillCooldown = NebulaAPI.Configurations.Configuration("options.role.devotedwolf.killcooldown", (0f, 120f, 0.25f), 30f);
    static private FloatConfiguration DevotedWolfReduceKillCooldown = NebulaAPI.Configurations.Configuration("options.role.devotedwolf.reduce", (0f, 120f, 0.25f), 15f);
    public override Ability CreateAbility(Player player, int[] arguments) => new Ability(player, arguments.Length >= 1 ? arguments[0] == 1 : false);

    static internal Image IconImage = NebulaAPI.AddonAsset.GetResource("RoleIcon/DevotedWolf.png")!.AsImage(100f)!;
    Image? DefinedAssignable.IconImage => IconImage;
    AbilityAssignmentStatus DefinedRole.AssignmentStatus => AbilityAssignmentStatus.KillersSide;
    static public readonly DevotedWolf MyRole = new();

    public class Ability : AbstractPlayerUsurpableAbility, IPlayerAbility
    {
        bool IPlayerAbility.HideKillButton => !(equipButton?.IsBroken ?? false);
        ModAbilityButton equipButton = null!;
        static Image buttonImage = NebulaAPI.AddonAsset.GetResource("Button.png")!.AsImage(115f);

        //役職
        int[] IPlayerAbility.AbilityArguments => [IsUsurped ? 1 : 0];
        static private List<Player> Devoted = new List<Player>();
        private byte devotedPlayer;
        void CheckPlayers()
        {
            var devoted = Player.AllPlayers.Where(devoplayer => !devoplayer.AmOwner && !devoplayer.IsDead).ToArray();
            if (devoted.Length == 0) devotedPlayer = byte.MaxValue;
            else devotedPlayer = devoted[System.Random.Shared.Next(devoted.Length)].PlayerId;
        }
        Player GetDevotedPlayer()
        {
            if (devotedPlayer == byte.MaxValue)
            {
                return null;
            }
            var player = Player.AllPlayers.FirstOrDefault(p => p.PlayerId == devotedPlayer);

            return player;
        }

        private float FirstKillCool = DevotedWolfKillCooldown;
        private bool isDevotedDead = false;
        private float DeadCoolDown = DevotedWolfKillCooldown - DevotedWolfReduceKillCooldown;
        [Local]
        void RoleInfoVisibilityLocalEvent(PlayerCheckRoleInfoVisibilityLocalEvent ev)
        {
            if (GetDevotedPlayer() != null && GetDevotedPlayer() == ev.Player) ev.CanSeeRole = true;
        }


        public Ability(Player player, bool isUsurped) : base(player, isUsurped)
        {
            


            if (AmOwner)
            {

                CheckPlayers();
                GetDevotedPlayer();

                var PlayerTracker = NebulaAPI.Modules.PlayerTracker(this, MyPlayer);
                PlayerTracker.SetColor(MyRole.RoleColor);
                var killButton = NebulaAPI.Modules.AbilityButton(this, MyPlayer, Virial.Compat.VirtualKeyInput.Ability, FirstKillCool, "devotedkill", buttonImage, _ => PlayerTracker.CurrentTarget != null && PlayerTracker.CurrentTarget != GetDevotedPlayer() && GetDevotedPlayer() != null);
                
                if (GetDevotedPlayer().IsDead)
                {
                    float DeadKillCool = DevotedWolfKillCooldown - DevotedWolfReduceKillCooldown;
                    killButton = null!;
                    killButton.StartCoolDown();
                }
                
                killButton.OnClick = _ =>
                {
                    MyPlayer.MurderPlayer(PlayerTracker.CurrentTarget, PlayerState.Dead, EventDetail.Kill, Virial.Game.KillParameter.NormalKill);
                    if (GetDevotedPlayer().IsDead || GetDevotedPlayer() == null)
                    {
                        killButton.CoolDownTimer!.Start(DeadCoolDown);
                    }
                    else
                    {
                        killButton.StartCoolDown();
                    }
                    
                };
                
                [Local]
                void OnUpdate(UpdateEvent ev)
                {
                    if (GetDevotedPlayer().IsDead || GetDevotedPlayer() == null)
                    {
                        killButton.CoolDownTimer!.Start(DeadCoolDown);
                    }

                }
            }
        }
        
    }
}