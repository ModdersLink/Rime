using System.IO;
using RimeLib.Animation.Authoring;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Builds new motions for one weapon into a verified superbundle and writes motions.json. The request: {\"id\": a new name for this build, \"weapon\": an inspect_animation request, \"unlock\": the instance of the weapon's unlock, for sounds at markers, \"folder\": the folder of the Actions, \"motions\": [{\"controller\": clip controller node to replace, \"action\": file name of a Blender Action}]}.")]
    public class BuildWeaponMotionsCommand : JsonCommand<WeaponMotionRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, "motions.json");

        protected override object Run(GameContext p_Game, WeaponMotionRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Mounter = p_Game.GetMounter();
            return AssetBuild.WeaponMotions(p_Request, Require<IWeaponMotionBuilder>(s_Mounter), s_Mounter, p_Output);
        }
    }
}
