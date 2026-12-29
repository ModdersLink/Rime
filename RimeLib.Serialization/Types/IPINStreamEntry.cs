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
	/// PINStreamEntry, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IPINStreamEntry
	{
		/// <remarks>
		/// PinStreamName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string PinStreamName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FixedEventStream: 'FixedEventStreamData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFixedEventStreamData? FixedEventStream
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
