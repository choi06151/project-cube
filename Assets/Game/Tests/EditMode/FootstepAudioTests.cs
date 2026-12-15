using System;
using CUBE.Audio;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>발소리 재질 고르기, 발걸음 간격, 변형 고르기.</summary>
    public class FootstepAudioTests
    {
        [TestCase(BiomeKind.Grass, FootstepMaterial.Grass)]
        [TestCase(BiomeKind.Forest, FootstepMaterial.Leaves)]
        [TestCase(BiomeKind.Snow, FootstepMaterial.Snow)]
        [TestCase(BiomeKind.Ice, FootstepMaterial.Ice)]
        [TestCase(BiomeKind.Volcano, FootstepMaterial.Stone)]
        [TestCase(BiomeKind.Lake, FootstepMaterial.Dirt)]
        [TestCase(BiomeKind.Desert, FootstepMaterial.Sand)]
        [TestCase(BiomeKind.Crystal, FootstepMaterial.Crystal)]
        [TestCase(BiomeKind.Mushroom, FootstepMaterial.Mycelium)]
        public void PlainZone_UsesBiomeDefaultMaterial(BiomeKind biome, FootstepMaterial expected)
        {
            Assert.That(FootstepSurface.Of(biome, SurfaceZone.Plain), Is.EqualTo(expected));
        }

        [TestCase(SurfaceZone.CartPath, FootstepMaterial.Dirt)]
        [TestCase(SurfaceZone.Shore, FootstepMaterial.Dirt)]
        [TestCase(SurfaceZone.Grove, FootstepMaterial.Leaves)]
        [TestCase(SurfaceZone.Clearing, FootstepMaterial.Leaves)]
        [TestCase(SurfaceZone.PackedSnow, FootstepMaterial.Snow)]
        [TestCase(SurfaceZone.DeepSnow, FootstepMaterial.Snow)]
        [TestCase(SurfaceZone.FrostRim, FootstepMaterial.Snow)]
        [TestCase(SurfaceZone.SmoothIce, FootstepMaterial.Ice)]
        [TestCase(SurfaceZone.Crevasse, FootstepMaterial.Water)]
        [TestCase(SurfaceZone.Basalt, FootstepMaterial.Stone)]
        [TestCase(SurfaceZone.LavaGroove, FootstepMaterial.Stone)]
        [TestCase(SurfaceZone.Sandstone, FootstepMaterial.Stone)]
        [TestCase(SurfaceZone.HostRock, FootstepMaterial.Stone)]
        [TestCase(SurfaceZone.ShallowWater, FootstepMaterial.Water)]
        [TestCase(SurfaceZone.DeepWater, FootstepMaterial.Water)]
        [TestCase(SurfaceZone.DuneWindward, FootstepMaterial.Sand)]
        [TestCase(SurfaceZone.DuneSlip, FootstepMaterial.Sand)]
        [TestCase(SurfaceZone.CrystalVein, FootstepMaterial.Crystal)]
        [TestCase(SurfaceZone.MyceliumFloor, FootstepMaterial.Mycelium)]
        [TestCase(SurfaceZone.CapShelf, FootstepMaterial.Mycelium)]
        public void NamedZone_UsesItsOwnMaterial_WhateverTheBiome(SurfaceZone zone, FootstepMaterial expected)
        {
            foreach (BiomeKind biome in Enum.GetValues(typeof(BiomeKind)))
            {
                Assert.That(FootstepSurface.Of(biome, zone), Is.EqualTo(expected), $"{biome}/{zone}");
            }
        }

        [Test]
        public void StandingStill_NeverSteps()
        {
            var cadence = new FootstepCadence(3f);
            for (int i = 0; i < 100; i++)
            {
                Assert.That(cadence.Advance(0f, true), Is.False);
            }
        }

        [Test]
        public void StartingToWalk_StepsAfterHalfStride_ThenEveryStride()
        {
            var cadence = new FootstepCadence(3f);
            Assert.That(cadence.Advance(1.4f, true), Is.False);
            Assert.That(cadence.Advance(0.2f, true), Is.True);
            Assert.That(cadence.Advance(2.8f, true), Is.False);
            Assert.That(cadence.Advance(0.3f, true), Is.True);
        }

        [Test]
        public void WalkingTenStrides_GivesTenOrElevenSteps()
        {
            var cadence = new FootstepCadence(3f);
            int steps = 0;
            for (int i = 0; i < 300; i++)
            {
                steps += cadence.Advance(0.1f, true) ? 1 : 0;
            }

            Assert.That(steps, Is.InRange(10, 11));
        }

        [Test]
        public void Airborne_NeverSteps_AndRestartsAtHalfStrideAfterLanding()
        {
            var cadence = new FootstepCadence(3f);
            cadence.Advance(1.0f, true);
            Assert.That(cadence.Advance(10f, false), Is.False);
            Assert.That(cadence.Advance(1.4f, true), Is.False);
            Assert.That(cadence.Advance(0.2f, true), Is.True);
        }

        [Test]
        public void Stopping_RestartsAtHalfStride()
        {
            var cadence = new FootstepCadence(3f);
            cadence.Advance(2.5f, true);
            cadence.Advance(0f, true);
            Assert.That(cadence.Advance(1.4f, true), Is.False);
            Assert.That(cadence.Advance(0.2f, true), Is.True);
        }

        [Test]
        public void Variant_NeverRepeatsPrevious_AndCoversAll()
        {
            var seen = new bool[3];
            for (int r = 0; r < 100; r++)
            {
                double roll = r / 100.0;
                for (int previous = -1; previous < 3; previous++)
                {
                    int pick = FootstepVariant.Pick(previous, 3, roll);
                    Assert.That(pick, Is.InRange(0, 2));
                    Assert.That(pick, Is.Not.EqualTo(previous));
                    seen[pick] = true;
                }
            }

            Assert.That(seen, Is.All.True);
        }

        [Test]
        public void Variant_WithOneClip_AlwaysZero_WithNoneMinusOne()
        {
            Assert.That(FootstepVariant.Pick(0, 1, 0.7), Is.EqualTo(0));
            Assert.That(FootstepVariant.Pick(-1, 0, 0.7), Is.EqualTo(-1));
        }
    }
}
