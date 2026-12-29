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
	/// BWMapGroup, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWMapGroup :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MapGroupId: 'Guid' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in DAI.<br/>
		/// </remarks>
		Guid MapGroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaMaps: 'BWFloorMap[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBWFloorMap> AreaMaps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicPins: 'BWCharacterMapPinState[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBWCharacterMapPinState> DynamicPins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
