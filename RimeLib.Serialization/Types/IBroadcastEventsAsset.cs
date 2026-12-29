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
	/// BroadcastEventsAsset, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IBroadcastEventsAsset :
		IAsset
	{
		/// <remarks>
		/// Events: 'BroadcastEvent[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IBroadcastEvent?> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
