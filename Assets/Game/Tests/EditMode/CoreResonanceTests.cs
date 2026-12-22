using CUBE.Combat;
using CUBE.Resonance;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class CoreResonanceTests
    {
        [Test]
        public void EmptyOrLoneParts_DoNotResonate()
        {
            Assert.That(Of(null, null, null).Kind, Is.EqualTo(ResonanceKind.None));
            Assert.That(Of(BiomeKind.Grass, null, null).Kind, Is.EqualTo(ResonanceKind.None));
            Assert.That(Of(BiomeKind.Grass, BiomeKind.Snow, null).Kind, Is.EqualTo(ResonanceKind.None));
        }

        [Test]
        public void ThreeAlike_ArePure()
        {
            CoreResonance pure = Of(BiomeKind.Lake, BiomeKind.Lake, BiomeKind.Lake);
            Assert.That(pure.Kind, Is.EqualTo(ResonanceKind.Pure));
            Assert.That(pure.Biome, Is.EqualTo(BiomeKind.Lake));
        }

        [TestCase(BiomeKind.Ice, BiomeKind.Ice, BiomeKind.Snow)]
        [TestCase(BiomeKind.Ice, BiomeKind.Snow, BiomeKind.Ice)]
        [TestCase(BiomeKind.Snow, BiomeKind.Ice, BiomeKind.Ice)]
        [TestCase(BiomeKind.Ice, BiomeKind.Ice, null)]
        [TestCase(null, BiomeKind.Ice, BiomeKind.Ice)]
        public void TwoAlike_ArePartial_WhereverTheySit(BiomeKind? top, BiomeKind? left, BiomeKind? right)
        {
            CoreResonance partial = Of(top, left, right);
            Assert.That(partial.Kind, Is.EqualTo(ResonanceKind.Partial));
            Assert.That(partial.Biome, Is.EqualTo(BiomeKind.Ice));
        }

        [Test]
        public void ThreeDifferent_AreChaos()
        {
            CoreResonance chaos = Of(BiomeKind.Grass, BiomeKind.Snow, BiomeKind.Lake);
            Assert.That(chaos.Kind, Is.EqualTo(ResonanceKind.Chaos));
            Assert.That(chaos.Biome, Is.Null);
        }

        [Test]
        public void EveryResonance_HasAName()
        {
            for (int b = 0; b < BiomeMap.BiomeCount; b++)
            {
                var biome = (BiomeKind)b;
                BiomeKind other = biome == BiomeKind.Grass ? BiomeKind.Snow : BiomeKind.Grass;
                Assert.That(ResonanceCatalog.NameOf(Of(biome, biome, biome)), Is.Not.Empty);
                Assert.That(ResonanceCatalog.EffectOf(Of(biome, biome, other)), Is.Not.Empty);
            }

            Assert.That(ResonanceCatalog.NameOf(default), Is.Null);
        }

        private static CoreResonance Of(BiomeKind? top, BiomeKind? left, BiomeKind? right)
        {
            var core = new TriCore();
            Put(core, TriCoreFace.Mobility, top);
            Put(core, TriCoreFace.Skill, left);
            Put(core, TriCoreFace.Fate, right);
            return CoreResonance.Of(core);
        }

        private static void Put(TriCore core, TriCoreFace face, BiomeKind? part)
        {
            if (part is { } biome)
            {
                core.Equip(face, biome);
            }
        }
    }
}
