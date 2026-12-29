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
	/// CascadingGameEventsListEntryStrategy, declared in Casablanca, Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ICascadingGameEventsListEntryStrategy :
		IGameEventsListEntryStrategy
	{
		/// <remarks>
		/// MinTimeBetweenNewRows: 'Float32' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.2 in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MinTimeBetweenNewRows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRowTimeToLive: 'Float32' in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MinRowTimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
