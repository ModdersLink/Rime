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
	/// TrackedAction_PickupGadget, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ITrackedAction_PickupGadget :
		ITrackedAction_Pickup
	{
		/// <remarks>
		/// GadgetsToCount: 'GadgetType[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<GadgetType> GadgetsToCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
