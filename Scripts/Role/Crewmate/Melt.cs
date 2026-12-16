//この役職は私が作成した4つ目の役職であり、見るに堪えない書き方をしていたりするかもしれませんが、どうか多めに見てください。
//作成者:みどこふ/Midnight_coffie
using BepInEx.Unity.IL2CPP.Utils.Collections;
using GameCore;
using Nebula;
using Nebula.Behavior;
using Nebula.Game;
using Nebula.Game.Statistics;
using Nebula.Modules;
using Nebula.Modules.ScriptComponents;
using Nebula.Player;
using Nebula.Roles;
using Nebula.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.IO.LowLevel.Unsafe;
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


public class Melt : DefinedSingleAbilityRoleTemplate<Melt.Ability>, DefinedRole, IAssignableDocument
{
    private Melt() : base("melt", Color.Yellow, RoleCategory.CrewmateRole, NebulaTeams.CrewmateTeam, [MeltSpeedTurnOption, MeltSpeedOption, MeltSightTurnOption, MeltSightOption, MeltKillTurnOption, MeltKillOption, MeltDeadTurnOption])
    {
        base.ConfigurationHolder!.Illustration = NebulaAPI.AddonAsset.GetResource("RoleImage/Melt.png")!.AsImage(115f);
    }
    bool IAssignableDocument.HasTips => false;
    bool IAssignableDocument.HasAbility => true;
    //ドキュメント
    static Image SpeedImage = NebulaAPI.AddonAsset.GetResource("MeltSpeedButton.png")!.AsImage(115f);
    static Image EyesightImage = NebulaAPI.AddonAsset.GetResource("MeltFindButton.png")!.AsImage(115f);
    static Image KillImage = NebulaAPI.AddonAsset.GetResource("MeltKillButton.png")!.AsImage(115f);
    static Image MeltedImage = NebulaAPI.AddonAsset.GetResource("MeltedButton.png")!.AsImage(115f);
    IEnumerable<AssignableDocumentImage> IAssignableDocument.GetDocumentImages()
    {
        yield return new(SpeedImage, "role.melt.ability.fast");
        yield return new(EyesightImage, "role.melt.ability.eyesight");
        yield return new(KillImage, "role.melt.ability.meltkill");
        yield return new(MeltedImage, "role.melt.ability.melted");
    }
    public override Ability CreateAbility(Player player, int[] arguments) => new Ability(player, arguments.Length >= 1 ? arguments[0] == 1 : false);

    //設定
    static private IntegerConfiguration MeltSpeedTurnOption = NebulaAPI.Configurations.Configuration("options.role.melt.speedturn", (1, 20, 1), 3);
    static private FloatConfiguration MeltSpeedOption = NebulaAPI.Configurations.Configuration("options.role.melt.speed", (0f, 20f, 0.25f), 1.5f);
    static private IntegerConfiguration MeltSightTurnOption = NebulaAPI.Configurations.Configuration("options.role.melt.sightturn", (1, 20, 1), 4);
    static private FloatConfiguration MeltSightOption = NebulaAPI.Configurations.Configuration("options.role.melt.sight", (0f, 20f, 0.25f), 1.5f);
    static private IntegerConfiguration MeltKillTurnOption = NebulaAPI.Configurations.Configuration("options.role.melt.killturn", (1, 20, 1), 5);
    static private FloatConfiguration MeltKillOption = NebulaAPI.Configurations.Configuration("options.role.melt.kill", (0f, 120f, 2.5f), 15f, FloatConfigurationDecorator.Second);
    static private IntegerConfiguration MeltDeadTurnOption = NebulaAPI.Configurations.Configuration("options.role.melt.deadturn", (1, 20, 1), 6);

    static internal Image IconImage = NebulaAPI.AddonAsset.GetResource("RoleIcon/MeltIcon.png")!.AsImage(100f)!;
    Image? DefinedAssignable.IconImage => IconImage;

    AbilityAssignmentStatus DefinedRole.AssignmentStatus => AbilityAssignmentStatus.CannotLoad;
    static public readonly Melt MyRole = new();
    public class Ability : AbstractPlayerUsurpableAbility, IPlayerAbility
    {
        static Image buttonImage = NebulaAPI.AddonAsset.GetResource("MeltKillButton.png")!.AsImage(115f);

        //役職
        int[] IPlayerAbility.AbilityArguments => [IsUsurped ? 1 : 0];
        //変数の追加
        private int MeltCount = 0;
        void onMeetingStart(MeetingStartEvent ev)
        {
            MeltCount += 1;
            if (MeltCount >= MeltSightTurnOption)
            {
                MyPlayer.GainAttribute(PlayerAttributes.Eyesight, float.PositiveInfinity, MeltSightOption, false, 0);
            }
            if (MeltCount >= MeltSpeedTurnOption)
            {
                MyPlayer.GainSpeedAttribute(MeltSpeedOption, float.PositiveInfinity, false, 100);
            }
            if (MeltCount >= MeltDeadTurnOption)
            {
                MyPlayer.Suicide(Nebula.Player.PlayerState.Suicide, Nebula.Game.Statistics.EventDetail.Kill, KillParameter.NormalKill);
            }
        }
        
        public Ability(Player player, bool isUsurped) : base(player, isUsurped)
        {
            if (AmOwner)
            {
                var PlayerTracker = NebulaAPI.Modules.PlayerTracker(this, MyPlayer);
                PlayerTracker.SetColor(MyRole.RoleColor);
                var meltkillButton = NebulaAPI.Modules.AbilityButton(this, MyPlayer, Virial.Compat.VirtualKeyInput.Ability, MeltKillOption, "meltkill", buttonImage, _ => PlayerTracker.CurrentTarget != null && MeltCount >= MeltKillTurnOption);
                meltkillButton.OnClick = _ =>
                {
                    MyPlayer.MurderPlayer(PlayerTracker.CurrentTarget, PlayerState.Dead, EventDetail.Kill, Virial.Game.KillParameter.NormalKill);
                    meltkillButton.StartCoolDown();
                };
            }
        }
    }
}