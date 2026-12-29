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
	/// ListenTrigger_FirstDown, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 41 in Madden25, 47 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_FirstDown :
		IListenTrigger
	{
		/// <remarks>
		/// ShouldFireForOffTD: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: true in Madden26.<br/>
		/// </remarks>
		bool ShouldFireForOffTD
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
