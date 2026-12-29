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
	/// CSMWaypointTask, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of WaypointTask.RequiresPrecision: true in Contact.<br/>
	/// </remarks>
	public interface ICSMWaypointTask :
		IWaypointTask
	{
		/// <remarks>
		/// CSMState: 'CSMStateReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICSMStateReference? CSMState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
