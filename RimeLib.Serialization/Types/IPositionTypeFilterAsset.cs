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
	/// PositionTypeFilterAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IPositionTypeFilterAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RuntimeFilter: 'PositionTypeRuntimeFilter' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { RequiredOpenSidesMask: 0, RequiredBlockedSidesMask: 0, FilterTypeFlags: 0, _field_0x1ea1ce43: 255 } in Glacier.<br/>
		/// </remarks>
		IPositionTypeRuntimeFilter RuntimeFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
