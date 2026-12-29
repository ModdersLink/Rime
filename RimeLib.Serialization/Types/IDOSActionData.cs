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
	/// DOSActionData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// Default of CommanderActionBaseData.ActionType: 5 in Havana.<br/>
	/// Default of CommanderActionBaseData.AllowRemovalOfFirstInstance: true in Havana.<br/>
	/// </remarks>
	public interface IDOSActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// JamRadius: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 50.0 in Havana.<br/>
		/// </remarks>
		float JamRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
