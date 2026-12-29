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
	/// ExitVehicleActionData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IExitVehicleActionData :
		ITrialActionData
	{
		/// <remarks>
		/// Players: 'TrialPlayerSelector' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { VehicleIndex: -1, Mode: 0, PlayerIndex: 0 } in Glacier.<br/>
		/// </remarks>
		ITrialPlayerSelector Players
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseExitPoint: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool UseExitPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
