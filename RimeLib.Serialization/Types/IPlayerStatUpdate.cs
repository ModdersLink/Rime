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
	/// PlayerStatUpdate, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IPlayerStatUpdate
	{
		/// <remarks>
		/// StatUpdate: 'StatUpdate' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { StatValue: -1, StatKeyIndex: -1 } in Kingston.<br/>
		/// </remarks>
		IStatUpdate StatUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'UInt8' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 255 in Kingston.<br/>
		/// </remarks>
		byte PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
