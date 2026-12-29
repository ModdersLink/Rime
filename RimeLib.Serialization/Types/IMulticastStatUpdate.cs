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
	/// MulticastStatUpdate, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IMulticastStatUpdate
	{
		/// <remarks>
		/// StatUpdate: 'StatUpdate' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { StatValue: -1, StatKeyIndex: -1 } in Glacier.<br/>
		/// </remarks>
		IStatUpdate StatUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 255 in Glacier.<br/>
		/// </remarks>
		byte PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
