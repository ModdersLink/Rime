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
	/// StateChangedEventData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in NFS12.<br/>
	/// </remarks>
	public interface IStateChangedEventData
	{
		/// <remarks>
		/// Event: 'EventSpec' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { Id: 0 } in NFS12.<br/>
		/// </remarks>
		IEventSpec Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventState: 'Int32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		int EventState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
