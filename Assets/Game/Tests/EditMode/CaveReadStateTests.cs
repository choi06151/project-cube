using CUBE.World;
using NUnit.Framework;

namespace CUBE.Tests.EditMode
{
    /// <summary>
    /// 청크가 굴 속 복셀을 읽는지(<see cref="CaveReadState"/>): 단면이 켜져도 먼 청크의 입력은 달라지지 않으므로 다시 만들 이유(서명)도 같아야 한다.
    /// </summary>
    public class CaveReadStateTests
    {
        private const int ChunkSize = 16;

        [Test]
        public void WithoutCutaway_EveryChunk_IsSurfaceRead()
        {
            Assert.AreEqual(CaveReadState.Surface, CaveReadState.Of(null, 3, 3, ChunkSize));
            Assert.AreEqual(CaveReadState.Surface, CaveReadState.Of(null, 40, 40, ChunkSize));
        }

        [Test]
        public void FarChunk_HasSameState_WithOrWithoutCutaway()
        {
            var cutaway = new CaveCutaway(5f * ChunkSize + 3f, 5f * ChunkSize + 3f, 100);

            Assert.AreEqual(CaveReadState.Of(null, 40, 40, ChunkSize), CaveReadState.Of(cutaway, 40, 40, ChunkSize),
                "먼 청크는 단면이 켜져도 메시 입력이 같아 서명이 같아야 한다(불필요한 재생성 방지)");
        }

        [Test]
        public void NearChunk_DiffersFromSurface_WhenCutawayIsOn()
        {
            var cutaway = new CaveCutaway(5f * ChunkSize + 3f, 5f * ChunkSize + 3f, 100);

            Assert.AreEqual(CaveReadState.CaveVoxels, CaveReadState.Of(cutaway, 5, 5, ChunkSize));
            Assert.AreNotEqual(CaveReadState.Surface, CaveReadState.Of(cutaway, 5, 5, ChunkSize));
        }

        [Test]
        public void ReadsCaveVoxels_MatchesState()
        {
            var cutaway = new CaveCutaway(5f * ChunkSize + 3f, 5f * ChunkSize + 3f, 100);

            Assert.IsTrue(CaveReadState.ReadsCaveVoxels(cutaway, 5, 5, ChunkSize));
            Assert.IsFalse(CaveReadState.ReadsCaveVoxels(cutaway, 40, 40, ChunkSize));
            Assert.IsFalse(CaveReadState.ReadsCaveVoxels(null, 5, 5, ChunkSize));
        }
    }
}
