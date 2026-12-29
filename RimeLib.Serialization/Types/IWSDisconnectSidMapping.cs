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
	/// WSDisconnectSidMapping, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IWSDisconnectSidMapping
	{
		/// <remarks>
		/// Reason: 'WSDisconnectReason' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		WSDisconnectReason Reason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReasonText: 'CString' in Whiteshark.<br/>
		/// Flags: LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		string ReasonText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
