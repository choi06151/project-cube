using CUBE.Combat;
using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests
{
    public sealed class TriCoreTests
    {
        [Test]
        public void NewCore_HasThreeEmptyFaces()
        {
            var core = new TriCore();

            Assert.IsNull(core[TriCoreFace.Mobility]);
            Assert.IsNull(core[TriCoreFace.Skill]);
            Assert.IsNull(core[TriCoreFace.Fate]);
        }

        [Test]
        public void Equip_ReplacesOnlyThatFaceAndReturnsThePreviousPart()
        {
            var core = new TriCore();

            Assert.IsNull(core.Equip(TriCoreFace.Skill, BiomeKind.Grass));
            Assert.AreEqual(BiomeKind.Grass, core.Equip(TriCoreFace.Skill, BiomeKind.Ice));
            Assert.AreEqual(BiomeKind.Ice, core[TriCoreFace.Skill]);
            Assert.IsNull(core[TriCoreFace.Mobility]);
            Assert.IsNull(core[TriCoreFace.Fate]);
        }

        [Test]
        public void Clear_EmptiesEveryFace()
        {
            var core = new TriCore();
            core.Equip(TriCoreFace.Mobility, BiomeKind.Snow);
            core.Equip(TriCoreFace.Fate, BiomeKind.Lake);

            core.Clear();

            Assert.IsNull(core[TriCoreFace.Mobility]);
            Assert.IsNull(core[TriCoreFace.Fate]);
        }
    }
}
