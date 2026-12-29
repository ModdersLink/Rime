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
	/// AirCanData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IAirCanData :
		IConsumableGstItemData
	{
		/// <remarks>
		/// AirCanType: 'AirCanType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		AirCanType AirCanType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirAmount: 'UInt16' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ushort AirAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
