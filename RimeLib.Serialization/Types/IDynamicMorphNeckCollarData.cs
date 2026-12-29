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
	/// DynamicMorphNeckCollarData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of DynamicMorphData.FacePoserSlotPrefix: "" in Morrison.<br/>
	/// Default of DynamicMorphData.MeshWrapEnabled: false in Morrison.<br/>
	/// </remarks>
	public interface IDynamicMorphNeckCollarData :
		IDynamicMorphData
	{
		/// <remarks>
		/// DefaultUniversalBlendingAsset: 'BWNeckCollarBlendingAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWNeckCollarBlendingAsset? DefaultUniversalBlendingAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsUniversalNeckCollar: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsUniversalNeckCollar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
