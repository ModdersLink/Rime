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
	/// MappedBusPair, declared in FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IMappedBusPair
	{
		/// <remarks>
		/// First: 'MappedBusHandle' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { BusIndex: 0 } in FC25, Madden25, Madden26, { BusIndex: 65535 } in FC26, Glacier, Morrison.<br/>
		/// </remarks>
		IMappedBusHandle First
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Second: 'MappedBusHandle' in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { BusIndex: 0 } in FC25, Madden25, Madden26, { BusIndex: 65535 } in FC26, Glacier, Morrison.<br/>
		/// </remarks>
		IMappedBusHandle Second
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
