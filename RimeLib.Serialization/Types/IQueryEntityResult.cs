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
	/// QueryEntityResult, declared in Casablanca, Contact, Glacier, Incom, Kingston, Roboto, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Roboto, Walrus, Blittable | ValueType in Contact, Glacier, Kingston, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IQueryEntityResult
	{
		/// <remarks>
		/// QueryEntityResultUniquID: 'UInt64' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ulong QueryEntityResultUniquID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unused: 'UInt32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		uint Unused
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointerCastToInt: 'UInt64' in Contact, Roboto, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Roboto, Tunguska, Whiteshark.<br/>
		/// Default: 0 in Contact, Roboto, Tunguska, Whiteshark.<br/>
		/// </remarks>
		ulong PointerCastToInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// unused: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint unused
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
