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
	/// RemoteEventProperty, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRemoteEventProperty
	{
		/// <remarks>
		/// PointerCastToInt: 'UInt64' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ulong PointerCastToInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyId: 'Int32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int PropertyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
