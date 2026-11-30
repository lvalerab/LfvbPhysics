using Core.Fields.Electromagnetic;
using Core.Fields.Gravity;
using Core.Particulas;
using LfvbPhysics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Viewer.Scenes.Dinamica
{
    public class DinamicaScena:GeneralScena
    {

        public readonly List<Particula> Particulas = new();
        public Core.Maths.Vector3D Gravity = new(0, 0, 0);
        public Core.Maths.Vector3D E = new(0, 0, 0);   // campo eléctrico
        public Core.Maths.Vector3D B = new(0, 0, 0);     // campo magnético

        public DinamicaScena()
        {
            Reset();
        }

        public DinamicaScena(World world)
        {
            this.world = world;
            this.world.Campos.Add(new UniformMagnetic(B));
            this.world.Campos.Add(new UniformElectric(E));
            this.world.Campos.Add(new UniformGravity(Gravity));
            Reset();
        }

        public override void Reset()
        {
            Time = 0;
            this.world.ResetParticulas();
        }
        public override void Step(double dt)
        {
            this.world.Update(dt);
            Time += dt;
        }
    }
}
