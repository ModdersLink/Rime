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
	/// SubtitleMessageEntityInfo, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISubtitleMessageEntityInfo :
		IMessageEntityInfo
	{
		/// <remarks>
		/// MessageSid: 'CString' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string MessageSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayTime: 'Float32' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 5.0 in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float DisplayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
