    using System;
    using System.Collections.Generic;
    using Microsoft.Xna.Framework;

    namespace MonoGameLibrary.Graphics;


    public class Animation
    {
        public List<TextureRegion> Frames = new List<TextureRegion>();
        public string Name;
        public TimeSpan BaseDelay = TimeSpan.FromSeconds(1);
    }