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
	/// PersonalizationLoadoutPaintJobRegion, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPersonalizationLoadoutPaintJobRegion
	{
		/// <remarks>
		/// Material: 'PersonalizationLoadoutMaterial' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Material: null, Library: null, MaterialId: "00000000-0000-0000-0000-000000000000", LibraryId: "00000000-0000-0000-0000-000000000000" } in Morrison.<br/>
		/// </remarks>
		IPersonalizationLoadoutMaterial Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Metal: 'PersonalizationMetalPlating' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPersonalizationMetalPlating? Metal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Colors: 'Vec3[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IVec3> Colors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetalId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid MetalId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatternId: 'Guid' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Morrison.<br/>
		/// </remarks>
		Guid PatternId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
