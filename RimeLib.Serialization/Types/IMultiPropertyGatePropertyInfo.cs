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
	/// MultiPropertyGatePropertyInfo, declared in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, ValueType in Glacier, Kingston, Blittable | ValueType in Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IMultiPropertyGatePropertyInfo
	{
		/// <remarks>
		/// TypeHash: 'UInt32' in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		uint TypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyHash: 'UInt32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		uint PropertyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeInfo: 'TypeRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// </remarks>
		TypeRef TypeInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
