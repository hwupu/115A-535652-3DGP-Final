using System.IO;
using Project3DGP.Game.Levels.Lake;
using UnityEditor.Build;
using UnityEngine;

namespace Project3DGP.EditorTools
{
    // Include the current register directly, without a second source file under Assets.
    public sealed class EndingCreditsBuild : BuildPlayerProcessor
    {
        public override void PrepareForBuild(BuildPlayerContext context)
        {
            var path = Path.Combine(Path.GetDirectoryName(Application.dataPath), EndingCredits.FileName);
            if (!File.Exists(path)) throw new BuildFailedException("Missing " + path);
            context.AddAdditionalPathToStreamingAssets(path, EndingCredits.FileName);
        }
    }
}
