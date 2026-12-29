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
	/// MeshRuntimeDataContainer, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMeshRuntimeDataContainer :
		IDataContainer,
		IOwnedDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of MeshRuntimeDataContainer.MeshData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x06fdc1ba&gt;: '_type_0x06fdc1ba[]' from Glacier.<br/>
		/// IMeshRuntimeData: 'MeshRuntimeData' from Kingston.<br/>
		/// </remarks>
		public union MeshDataUnion(IList<I_type_0x06fdc1ba>, IMeshRuntimeData);

		/// <remarks>
		/// MeshData: '_type_0x06fdc1ba[]' in Glacier, 'MeshRuntimeData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { DiceExpression: null, MeshAsset: null, ShaderParameterOverrides: null, _field_0x27f157fa: null, ObjectVariation: null, ExcludedCullId: null, ClothAsset: null, _field_0xae349f14: null, StrandHairBindAsset: null, IncludedCullId: null, BlendShapesDofSet: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DebugReferenceObjectGuid: "00000000-0000-0000-0000-000000000000", DebugPrefabGuid: "00000000-0000-0000-0000-000000000000", AlignWithWorldFov: false, RenderIn3PForeground: false, RenderIn3P: false, RenderIn1p: false, RenderIn1PForeground: false } in Kingston.<br/>
		/// </remarks>
		MeshDataUnion MeshData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginalIndex: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		int OriginalIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
