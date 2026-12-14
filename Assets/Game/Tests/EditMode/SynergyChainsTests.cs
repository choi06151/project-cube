using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Inventory;
using NUnit.Framework;

namespace CUBE.Tests
{
    /// <summary>
    /// PRD "시너지 HUD"(2026-12-14 확정): 현재 조합으로 성립한 시너지를 왼쪽에 세로로 보이고, 각 시너지는
    /// '어떤 장비가 어떤 효과를 일으키고 → 어느 아이템이 그 효과에 반응하는지'를 발동 순서대로 보여준다.
    /// 근거는 기존 연계 판정(<see cref="ItemChainTerms"/>)이다.
    /// </summary>
    public sealed class SynergyChainsTests
    {
        [Test]
        public void PushItemAndWallItem_FormOneSynergy_InTriggerOrder()
        {
            // 003 근접 → 밀려남, 004 벽 충돌 → 비틀거림: 밀린 적이 벽에 부딪힌다.
            IReadOnlyList<Synergy> synergies = SynergyChains.Build(null, null, new[] { "003", "004" });
            Assert.AreEqual(1, synergies.Count);
            Synergy s = synergies[0];
            Assert.AreEqual("밀려남", s.Term);
            CollectionAssert.AreEqual(new[] { "003" }, s.Sources);
            CollectionAssert.AreEqual(new[] { "004" }, s.Reactors);
            CollectionAssert.AreEqual(new[] { "비틀거림" }, s.Results);
        }

        [Test]
        public void SingleItem_OrSelfFeedingItem_HasNoSynergy()
        {
            Assert.AreEqual(0, SynergyChains.Build(null, null, new[] { "003" }).Count);
            Assert.AreEqual(0, SynergyChains.Build(null, null, new[] { "072" }).Count, "젖음+투척→젖음 혼자는 시너지가 아니다");
        }

        [Test]
        public void WeaponEffect_CanBeTheSource()
        {
            string term = WeaponSynergyTerms.Of(WeaponEffectKind.WetSplash);
            Assert.AreEqual("젖음", term);
            IReadOnlyList<Synergy> synergies = SynergyChains.Build("W050", term, new[] { "033" });
            Assert.AreEqual(1, synergies.Count);
            CollectionAssert.AreEqual(new[] { "W050" }, synergies[0].Sources);
            CollectionAssert.AreEqual(new[] { "033" }, synergies[0].Reactors);
            CollectionAssert.AreEqual(new[] { "고정" }, synergies[0].Results);
        }

        [Test]
        public void ActionsAlone_DoNotFormSynergy()
        {
            // 처치 → 미끼(041)와 근접 아이템(G011)은 플레이어 행동으로만 이어진다.
            Assert.AreEqual(0, SynergyChains.Build(null, null, new[] { "041", "G011" }).Count);
        }

        [Test]
        public void UnknownWeaponEffect_HasNoTerm()
        {
            Assert.IsNull(WeaponSynergyTerms.Of(WeaponEffectKind.None));
        }
    }
}
