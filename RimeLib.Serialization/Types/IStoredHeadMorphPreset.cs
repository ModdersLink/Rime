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
	/// StoredHeadMorphPreset, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IStoredHeadMorphPreset
	{
		/// <remarks>
		/// PresetId: 'Guid' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Contact.<br/>
		/// </remarks>
		Guid PresetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetNameHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint PresetNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetMesh: 'MeshBaseAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMeshBaseAsset? PresetMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint VariationHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicMorph: 'DynamicMorphHeadData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDynamicMorphHeadData? DynamicMorph
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
