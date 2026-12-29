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
	/// DefinitionMesh, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDefinitionMesh :
		IDataContainer
	{
		/// <summary>
		/// The type of DefinitionMesh.TotalMeshCount, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Glacier.<br/>
		/// int: 'Int32' from Kingston.<br/>
		/// </remarks>
		public union TotalMeshCountUnion(uint, int);

		/// <remarks>
		/// Guid: 'Guid' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Kingston.<br/>
		/// </remarks>
		Guid Guid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectTag: 'CString' in Casablanca, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "" in Casablanca, Kingston.<br/>
		/// </remarks>
		string ObjectTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshData: 'MeshRuntimeData[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IMeshRuntimeData> MeshData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachOffset: 'LinearTransform' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca.<br/>
		/// </remarks>
		ILinearTransform AttachOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTagNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> RequiredTagNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredFalseTagNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> RequiredFalseTagNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacePoserLibrary: 'AntRef' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef FacePoserLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockAssets: 'UnlockAsset[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IUnlockAsset?> UnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntGameStates: 'WriteAntGameStateData[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IWriteAntGameStateData?> AntGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggeredTagNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> TriggeredTagNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5af77230: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string _field_0x5af77230
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletonData: 'DiceSkeletonData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDiceSkeletonData> SkeletonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BindPoseDeltaTransforms3p: 'MeshDefinitionBindPoseKey[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshDefinitionBindPoseKey> BindPoseDeltaTransforms3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionContainer: 'MeshDefinitionExpressionContainer' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMeshDefinitionExpressionContainer? ExpressionContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultUnlockAsset: 'UnlockAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IUnlockAsset? DefaultUnlockAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartStateData: 'DiceSkeletonPartStateData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceSkeletonPartStateData?> PartStateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// boundingBoxes: 'AxisAlignedBox[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAxisAlignedBox> boundingBoxes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc395eddb: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string _field_0xc395eddb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TagsData: 'TagsRuntimeData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITagsRuntimeData> TagsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BindPoseBoneSets: 'MeshDefinitionBindPoseBoneSet[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshDefinitionBindPoseBoneSet> BindPoseBoneSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsData: 'DiceSkeletonPhysicsData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDiceSkeletonPhysicsData> PhysicsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x67c7e5dd: 'UInt16[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ushort> _field_0x67c7e5dd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BindPoseDeltaTransforms1p: 'MeshDefinitionBindPoseKey[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshDefinitionBindPoseKey> BindPoseDeltaTransforms1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe93d55a8: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string _field_0xe93d55a8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverLabels: 'VoiceOverLabel[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IVoiceOverLabel?> VoiceOverLabels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xcfbc2f7b: 'UInt16[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ushort> _field_0xcfbc2f7b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf8f6902a: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string _field_0xf8f6902a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa14eb39d: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0xa14eb39d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4b4d6f1f: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0x4b4d6f1f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0e2087e8: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0x0e2087e8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x84ea1678: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0x84ea1678
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalMeshCount: 'UInt32' in Glacier, 'Int32' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		TotalMeshCountUnion TotalMeshCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDefaultLook: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool IsDefaultLook
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x923d4909: 'BlueprintBundleReference' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Kingston.<br/>
		/// </remarks>
		IBlueprintBundleReference _field_0x923d4909
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x93e5f27e: 'BlueprintBundleReference' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Kingston.<br/>
		/// </remarks>
		IBlueprintBundleReference _field_0x93e5f27e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x761d0bee: 'BlueprintBundleReference' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Kingston.<br/>
		/// </remarks>
		IBlueprintBundleReference _field_0x761d0bee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockData: 'UnlockAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IUnlockAsset? UnlockData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizationTags: 'CategorizationTagCollection' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICategorizationTagCollection? CategorizationTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultUnlockAssetIndex: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint DefaultUnlockAssetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
