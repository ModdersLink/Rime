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
	/// PlayActionStateTask, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of WaypointTask.RequiresStop: true in Beyond.<br/>
	/// </remarks>
	public interface IPlayActionStateTask :
		IWaypointTask
	{
		/// <remarks>
		/// ActionState: 'WaypointActionState' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IWaypointActionState? ActionState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
