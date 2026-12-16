using Nebula.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Virial;
using Virial.Assignable;
using Color = Virial.Color;
using Image = Virial.Media.Image;
using Vector2 = Virial.Compat.Vector2;
using Vector3 = Virial.Compat.Vector3;

public static class Citations
{
    static public Citation TownOfHostK { get; private set; } = new("TownOfHostK", NebulaAPI.AddonAsset.GetResource("from/TownOfHost-K.png")!.AsImage(150f), new ColorTextComponent(Color.White, new RawTextComponent("Town Of Host K")), "https://github.com/KYMario/TownOfHost-K");
    static public Citation TownOfHostPKO { get; private set; } = new("TownOfHostPKO", NebulaAPI.AddonAsset.GetResource("from/TownOfHost-PKO.png")!.AsImage(150f), new ColorTextComponent(Color.White, new RawTextComponent("Town Of Host PKO")), "https://github.com/satokazoku/TownOfHost-Pko/");
}