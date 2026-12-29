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
	/// MappedBusAsset, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IMappedBusAsset :
		IAntAsset
	{
		/// <remarks>
		/// Handle: 'MappedBusHandle' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { BusIndex: 65535 } in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IMappedBusHandle Handle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
