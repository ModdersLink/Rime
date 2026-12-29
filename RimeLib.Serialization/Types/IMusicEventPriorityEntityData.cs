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
	/// MusicEventPriorityEntityData, declared in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IMusicEventPriorityEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MusicEventNames: 'CString[]' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<string> MusicEventNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
