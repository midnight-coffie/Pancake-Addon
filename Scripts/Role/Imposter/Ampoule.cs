using BepInEx.Unity.IL2CPP.Utils.Collections;
using GameCore;
using Nebula;
using Nebula.Behavior;
using Nebula.Game;
using Nebula.Game.Statistics;
using Nebula.Modules;
using Nebula.Modules.ScriptComponents;
using Nebula.Player;
using Nebula.Roles.Neutral;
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
using Virial.Components;
using Virial.Configuration;
using Virial.Events.Game.Meeting;
using Virial.Events.Player;
using Virial.Game;
using Virial.Media;
using Virial.Text;
using static Nebula.Roles.Impostor.Impostor;
using static Nebula.Roles.Impostor.Sniper;
using Color = Virial.Color;
using Image = Virial.Media.Image;
using Vector2 = Virial.Compat.Vector2;
using Vector3 = Virial.Compat.Vector3;

public class Ampoule : DefinedSingleAbilityRoleTemplate<Ampoule.Ability>, DefinedRole, IAssignableDocument
{
    private Ampoule() : base("ampoule", Virial.Color.ImpostorColor, RoleCategory.ImpostorRole, NebulaTeams.ImpostorTeam, [CrackCooldownOption, CrackKillOption])
    {
        base.ConfigurationHolder!.Illustration = NebulaAPI.AddonAsset.GetResource("RoleImage/Ampoule.png")!.AsImage(115f);
    }
    //能力ドキュメント
    static Image CrackImage = NebulaAPI.AddonAsset.GetResource("CrackButton.png")!.AsImage(115f);
    bool IAssignableDocument.HasTips => true;
    bool IAssignableDocument.HasAbility => true;
    IEnumerable<AssignableDocumentImage> IAssignableDocument.GetDocumentImages()
    {
        yield return new(CrackImage, "role.Ampoule.ability.crack");
    }

    MultipleAssignmentType DefinedRole.MultipleAssignment => MultipleAssignmentType.AsUniqueKillAbility;
    public override Ability CreateAbility(Player player, int[] arguments) => new Ability(player, arguments.Length >= 1 ? arguments[0] == 1 : false);

    static private FloatConfiguration CrackCooldownOption = NebulaAPI.Configurations.Configuration("options.role.ampoule.CrackCooldown", (2.5f, 120f, 2.5f), 10f, FloatConfigurationDecorator.Second);
    static private IntegerConfiguration CrackKillOption = NebulaAPI.Configurations.Configuration("options.role.ampoule.CrackKillOption", (1, 20, 1), 5);

    static internal Image IconImage = NebulaAPI.AddonAsset.GetResource("RoleIcon/AmpouleIcon.png")!.AsImage(100f)!;
    Image? DefinedAssignable.IconImage => IconImage;

    AbilityAssignmentStatus DefinedRole.AssignmentStatus => AbilityAssignmentStatus.KillersSide;
    static public readonly Ampoule MyRole = new Ampoule();
    public class Ability : AbstractPlayerUsurpableAbility, IPlayerAbility
    {
        static Image buttonImage = NebulaAPI.AddonAsset.GetResource("CrackButton.png")!.AsImage(115f);
        //キルボタン非表示
        bool IPlayerAbility.HideKillButton => !(equipButton?.IsBroken ?? false);
        ModAbilityButton equipButton = null!;

        int[] IPlayerAbility.AbilityArguments => [IsUsurped ? 1 : 0];
        //リスト・変数の作成
        static private List<Player> CrackedPlayer = new List<Player>();
        static private List<int> Cracked = new List<int>();
        private bool CrackFound = false;


        public IPlayerlike PlayerlikeId { get; }


        public Ability(Player player, bool isUsurped) : base(player, isUsurped)
        {
            if (AmOwner)
            {
                var PlayerTracker = NebulaAPI.Modules.PlayerTracker(this, MyPlayer);
                PlayerTracker.SetColor(MyRole.RoleColor);
                var crackButton = NebulaAPI.Modules.AbilityButton(this, MyPlayer, Virial.Compat.VirtualKeyInput.Ability, CrackCooldownOption, "crack", buttonImage, _ => PlayerTracker.CurrentTarget != null);
                crackButton.OnClick = _ =>
                {
                    
                    //何回割ったかの確認
                    CrackFound = false;
                    for (int i = 0; i < Cracked.Count; i++)
                    {
                        if (CrackedPlayer[i] == PlayerTracker.CurrentTarget)
                        {
                            Cracked[i] = Cracked[i] += 1;
                            CrackFound = true;
                            //ついでに設定数割ったかも確認する
                            if (Cracked[i] == CrackKillOption)
                            {
                                MyPlayer.MurderPlayer(CrackedPlayer[i], PlayerState.Dead, EventDetail.Kill, Virial.Game.KillParameter.RemoteKill);
                            }
                        }
                        else
                        {
                            CrackFound = false;
                        }
                    }
                    //CrackFoundがtrueになっていなければ割ったことがないのでリストに追加する
                    if (CrackFound == false)
                    {
                        CrackedPlayer.Add(PlayerTracker.CurrentTarget);
                        Cracked.Add(1);
                    }
                    crackButton.StartCoolDown();
                };
            }
        }
    }
}
