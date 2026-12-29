///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// VisualUnlockAsset, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IVisualUnlockAsset :
		IUnlockAsset
	{
		/// <summary>
		/// The type of VisualUnlockAsset.OutObjectBlueprint, which differs between games.
		/// </summary>
		/// <remarks>
		/// IObjectBlueprint?: 'ObjectBlueprint' from Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// IobjectBlueprint?: 'objectBlueprint' from Dingo.<br/>
		/// </remarks>
		public union OutObjectBlueprintUnion(IObjectBlueprint?, IobjectBlueprint?);

		/// <remarks>
		/// BlueprintBundleReference: 'BlueprintBundleReference' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Beyond, Excalibur, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null } in DAI, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, ParentBlueprintBundleReference: null, Parents: null, Name: "", AutoLoadBundles: null, ContainsControllable: false, Instanced: false } in Dingo, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, ParentBlueprintBundleReference: null, AutoLoadBundles: null, Name: "", ContainsControllable: false, Instanced: false } in Dingo_1.0.32.5, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, Name: "", ParentBlueprintBundleReference: null, Parents: null, AutoLoadBundles: null, Instanced: false, ContainsControllable: false } in FC25, FC26, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0 } }, Parents: null, ContainsControllable: false } in Havana, { Parents: null, Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Incom, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true } }, BaseBundleHash: 0 } in Jupiter, PVZGW1, Warsaw, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Parents: null, Name: "", ParentBlueprintBundleReference: null, ContainsControllable: false } in Madden25, Madden26, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison, { Parents: null, Settings: { Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in PVZGW3, { Parents: null, Settings: { Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true }, BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Roboto, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, Name: "", Parents: null, ContainsControllable: false } in Talladega.<br/>
		/// </remarks>
		IBlueprintBundleReference BlueprintBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstPersonBundle: 'BlueprintBundleReference' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Beyond, Excalibur, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in Casablanca, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Parents: null, ContainsControllable: false } in Contact, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null } in DAI, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, ParentBlueprintBundleReference: null, Parents: null, Name: "", AutoLoadBundles: null, ContainsControllable: false, Instanced: false } in Dingo, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, ParentBlueprintBundleReference: null, AutoLoadBundles: null, Name: "", ContainsControllable: false, Instanced: false } in Dingo_1.0.32.5, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, Name: "", ParentBlueprintBundleReference: null, Parents: null, AutoLoadBundles: null, Instanced: false, ContainsControllable: false } in FC25, FC26, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0 } }, Parents: null, ContainsControllable: false } in Havana, { Parents: null, Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Incom, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true } }, BaseBundleHash: 0 } in Jupiter, PVZGW1, Warsaw, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Parents: null, Name: "", ParentBlueprintBundleReference: null, ContainsControllable: false } in Madden25, Madden26, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison, { Parents: null, Settings: { Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" }, DynamicBundle: false }, Name: "", ContainsControllable: false } in PVZGW3, { Parents: null, Settings: { Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true }, BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Roboto, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, Name: "", Parents: null, ContainsControllable: false } in Talladega.<br/>
		/// </remarks>
		IBlueprintBundleReference FirstPersonBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualUnlockAntData: 'VisualUnlockAntData' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Whiteshark.<br/>
		/// </remarks>
		IVisualUnlockAntData? VisualUnlockAntData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutObjectBlueprint: 'ObjectBlueprint' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, 'objectBlueprint' in Dingo.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		OutObjectBlueprintUnion OutObjectBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualUnlockAssets: 'VisualUnlockAsset[]' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IVisualUnlockAsset?> VisualUnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoserLibrary: 'AntRef' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Incom, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Casablanca, Contact, Excalibur, Genesis, Incom, PVZGW2, Pamplona, Talladega, Tunguska, Walrus, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark, { AssetRef: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntRef FacePoserLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderIn1p: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool RenderIn1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnDemandLoaded: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Madden25, Madden26, Morrison, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, true in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool OnDemandLoaded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutClothObjectVariationNameHash: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		uint OutClothObjectVariationNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphDofSet: 'AntRef' in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAntRef MorphDofSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		uint Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableRenderForeground: 'Boolean' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool DisableRenderForeground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveMeshOnDeath: 'Boolean' in Casablanca, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska, Whiteshark.<br/>
		/// Default: false in Casablanca, Tunguska, Whiteshark.<br/>
		/// </remarks>
		bool RemoveMeshOnDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FaceposerLibraryIndex: 'Int32' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: -1 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		int FaceposerLibraryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8856ebfc: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x8856ebfc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x29214822: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x29214822
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOverlayEffectBlueprint: 'ObjectBlueprint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IObjectBlueprint? OutOverlayEffectBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualUnlockExclusionAssets: 'VisualUnlockAsset[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IVisualUnlockAsset?> VisualUnlockExclusionAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusionGroups: 'CString[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<string> ExclusionGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupName: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string GroupName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionalVisualUnlocks: 'ConditionalVisualUnlock[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IConditionalVisualUnlock> ConditionalVisualUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualIsNetworkedResource: 'Boolean' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: true in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool VisualIsNetworkedResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasClothColors: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool HasClothColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasNylonColors: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool HasNylonColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasLeatherColors: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool HasLeatherColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasCamoColors: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool HasCamoColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualAntGameStates: 'WriteAntGameStateData[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IWriteAntGameStateData?> VisualAntGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigScale: 'WriteFloatGameState' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IWriteFloatGameState? RigScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphTextureBlendDofSet: 'AntRef' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IAntRef MorphTextureBlendDofSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryIndex: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1 in Incom, Walrus.<br/>
		/// </remarks>
		int EntryIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableRender1pInForeground: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		bool DisableRender1pInForeground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCustomizationUnlock: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool IsCustomizationUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThirdPersonBundles: 'BlueprintBundleReference[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IBlueprintBundleReference> ThirdPersonBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstPersonBundles: 'BlueprintBundleReference[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IBlueprintBundleReference> FirstPersonBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
