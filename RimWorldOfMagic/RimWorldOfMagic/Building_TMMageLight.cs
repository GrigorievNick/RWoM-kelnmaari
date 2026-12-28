using Verse;
using UnityEngine;

namespace TorannMagic
{
    [StaticConstructorOnStartup]
    public class Building_TMMageLight : Building
    {

        private static readonly Material sunlightMat_1 = MaterialPool.MatFrom("Other/sunlight1", false);
        private static readonly Material sunlightMat_2 = MaterialPool.MatFrom("Other/sunlight2", false);
        private static readonly Material sunlightMat_3 = MaterialPool.MatFrom("Other/sunlight3", false);

        private int matRng = 0;
        private float matMagnitude = 1;
        private bool objectFloatingDown = false;
        private Vector3 objectPosition = default(Vector3);
        private float objectOffset = .5f;

        private bool initialized = false;

        protected override void Tick()
        {
            if(!initialized)
            {
                objectPosition = this.DrawPos;
                initialized = true;
            }
            base.Tick();
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);

            if (this.objectFloatingDown)
            {
                if (this.objectOffset < .35f)
                {
                    this.objectFloatingDown = false;
                }
                this.objectOffset -= .001f;
            }
            else
            {
                if (this.objectOffset > .6f)
                {
                    this.objectFloatingDown = true;
                }
                this.objectOffset += .001f;
            }

            this.objectPosition = this.DrawPos;
            this.objectPosition.z += this.objectOffset;
            this.objectPosition.y = Altitudes.AltitudeFor(AltitudeLayer.MoteOverhead);
            if (Visuals.TM_WaylithShaderEngine.UseGpuBuildingAndPipeVfx)
            {
                Material gpuMat = Visuals.TM_WaylithShaderEngine.PortalRiftMat;
                if (gpuMat != null)
                {
                    var block = Visuals.TM_WaylithShaderEngine.SharedBlock;
                    block.Clear();
                    block.SetVector(Visuals.TM_WaylithShaderEngine.PropRiftParams, new Vector4(Time.realtimeSinceStartup, 2f, 1.15f, Visuals.TM_WaylithShaderEngine.TierShaderValue));
                    block.SetVector(Visuals.TM_WaylithShaderEngine.PropRiftColor, new Vector4(0.55f, 0.88f, 1.00f, 0.95f));
                    block.SetVector(Visuals.TM_WaylithShaderEngine.PropRiftGlow, new Vector4(1.00f, 0.98f, 0.90f, (this.thingIDNumber % 23) * 0.7f));
                    Graphics.DrawMesh(Visuals.TM_WaylithShaderEngine.UnitUvQuad, Matrix4x4.TRS(this.objectPosition, Quaternion.identity, new Vector3(0.45f, 1f, 0.45f)), gpuMat, 0, null, 0, block);
                    return;
                }
            }
            float angle = Rand.Range(0, 360);
            Vector3 s = new Vector3(.35f, 1f, .35f);
            Matrix4x4 matrix = default(Matrix4x4);
            matrix.SetTRS(this.objectPosition, Quaternion.AngleAxis(angle, Vector3.up), s);
            Graphics.DrawMesh(MeshPool.plane10, matrix, TM_RenderQueue.mageLightMat, 0);
        }
    }
}
