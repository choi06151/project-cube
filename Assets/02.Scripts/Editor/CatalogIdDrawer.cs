using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Loot;
using CUBE.Workshop;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace CUBE.EditorTools
{
    /// <summary><see cref="CatalogIdAttribute"/> 칸을 이름·ID로 검색해 고르는 목록으로 그린다.</summary>
    [CustomPropertyDrawer(typeof(CatalogIdAttribute))]
    public sealed class CatalogIdDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            CatalogKind kind = ((CatalogIdAttribute)attribute).Kind;
            label = EditorGUI.BeginProperty(position, label, property);
            Rect field = EditorGUI.PrefixLabel(position, label);
            if (EditorGUI.DropdownButton(field, new GUIContent(Describe(kind, property.stringValue)), FocusType.Keyboard))
            {
                SerializedObject target = property.serializedObject;
                string path = property.propertyPath;
                new CatalogDropdown(kind, id =>
                {
                    target.Update();
                    target.FindProperty(path).stringValue = id;
                    target.ApplyModifiedProperties();
                }).Show(field);
            }

            EditorGUI.EndProperty();
        }

        private static string Describe(CatalogKind kind, string id)
        {
            foreach ((string Id, string Text, string _) entry in Entries(kind))
            {
                if (entry.Id == id)
                {
                    return entry.Text;
                }
            }

            return $"카탈로그에 없음: {id}";
        }

        private static IEnumerable<(string Id, string Text, string Group)> Entries(CatalogKind kind)
        {
            switch (kind)
            {
                case CatalogKind.Weapon:
                    yield return (Weapon.BareHands.Id, $"{Weapon.BareHands.Id} {Weapon.BareHands.DisplayName}", "무기");
                    foreach (Weapon weapon in WeaponCatalog.All)
                    {
                        yield return (weapon.Id, $"{weapon.Id} {weapon.DisplayName}", "무기");
                    }

                    break;
                case CatalogKind.Item:
                    foreach (ItemDefinition item in ThreeBiomeCatalogData.Catalog.All)
                    {
                        string group = ItemEffectCatalog.Of(item.Id).Status switch
                        {
                            ItemEffectStatus.Implemented => "작동",
                            ItemEffectStatus.NotConnected => "연결 미확인",
                            _ => "효과 미구현",
                        };
                        yield return (item.Id, $"{item.Id} {ThreeBiomeCatalogData.NameOf(item.Id)}", group);
                    }

                    break;
                default:
                    foreach (BiomeEnemySpec spec in WorkshopCatalog.Enemies)
                    {
                        yield return (spec.Slug, $"{spec.Name} ({spec.Slug})", WorkshopCatalog.BiomeNameOf(spec));
                    }

                    break;
            }
        }

        private sealed class CatalogDropdown : AdvancedDropdown
        {
            private readonly CatalogKind _kind;
            private readonly Action<string> _picked;

            public CatalogDropdown(CatalogKind kind, Action<string> picked)
                : base(new AdvancedDropdownState())
            {
                _kind = kind;
                _picked = picked;
                minimumSize = new Vector2(280f, 360f);
            }

            protected override AdvancedDropdownItem BuildRoot()
            {
                var root = new AdvancedDropdownItem("카탈로그");
                var groups = new Dictionary<string, AdvancedDropdownItem>();
                foreach ((string Id, string Text, string Group) entry in Entries(_kind))
                {
                    if (!groups.TryGetValue(entry.Group, out AdvancedDropdownItem group))
                    {
                        group = new AdvancedDropdownItem(entry.Group);
                        groups.Add(entry.Group, group);
                        root.AddChild(group);
                    }

                    group.AddChild(new CatalogItem(entry.Text, entry.Id));
                }

                return root;
            }

            protected override void ItemSelected(AdvancedDropdownItem item)
            {
                if (item is CatalogItem picked)
                {
                    _picked(picked.CatalogId);
                }
            }
        }

        private sealed class CatalogItem : AdvancedDropdownItem
        {
            public CatalogItem(string text, string catalogId)
                : base(text)
            {
                CatalogId = catalogId;
            }

            public string CatalogId { get; }
        }
    }
}
