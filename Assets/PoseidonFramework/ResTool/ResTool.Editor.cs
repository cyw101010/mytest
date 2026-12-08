using System.Collections.Generic;
using DragonU3DSDK.Asset;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.U2D;

namespace Framework.Res
{
    public partial class ResTool
    {
#if UNITY_EDITOR
        private T LoadFromEditor<T>(string path) where T : Object
        {
            path = FilePathTools.GetAssetEditorPath(path);

            var paths = new List<string>();

            AddSuffix(typeof(T), path, ref paths);

            foreach (var s in paths)
            {
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(s);
                if (asset != null) return asset;
            }


            return null;
        }

        private void AddSuffix(System.Type type, string name, ref List<string> path)
        {

            string MakeEnd(string name, string postFix)
            {
                if (!name.EndsWith(postFix))
                    name += postFix;

                return name;
            }

            if (type == typeof(Sprite))
            {
                var postFix = new[] { ".png", ".jpg", ".tga" };
                foreach (var s in postFix)
                    path.Add( MakeEnd(name,s));

                return;
            }

            if (type == typeof(Texture2D))
            {
                var postFix = new[] { ".png", ".jpg", ".tga" };
                foreach (var s in postFix)
                    path.Add(MakeEnd(name, s));

                return;
            }

            if (type == typeof(GameObject))
            {
                var postFix = new[] { ".prefab", ".FBX" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(AudioClip))
            {
                var postFix = new[] { ".mp3", ".wav" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(Material))
            {
                var postFix = new[] { ".mat" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(TextAsset))
            {
                var postFix = new[] { ".txt", ".json", ".xml", ".bytes" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(SpriteAtlas))
            {
                var postFix = new[] { ".spriteatlas", ".spriteatlasv2" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(TMP_FontAsset))
            {
                var postFix = new[] { ".asset" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(RuntimeAnimatorController))
            {
                var postFix = new[] { ".controller" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(SkeletonDataAsset))
            {
                var postFix = new[] { ".asset" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(SpineAtlasAsset))
            {
                var postFix = new[] { ".asset" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }


            if (type == typeof(PlayableAsset))
            {
                var postFix = new[] { ".playable" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(Object))
            {
                var postFix = new[] { "" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(ShaderVariantCollection))
            {
                var postFix = new[] { ".shadervariants" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }

            if (type == typeof(Shader))
            {
                var postFix = new[] { ".shader" };
                foreach (var s in postFix) path.Add(name + s);
                return;
            }
        }
#endif
    }
}