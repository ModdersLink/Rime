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
	/// BFUIElementColorizedTextFieldEntityData, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// Default of BFUIElementTextFieldEntityData.UseColorAsOverlay: true in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IBFUIElementColorizedTextFieldEntityData :
		IBFUIElementTextFieldEntityData,
		IUIElementTextFieldEntityData
	{
		/// <remarks>
		/// ColorizationData: 'BFUIColorizationData' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { ColorizationMode: 0, IconState: 0, SpectatorIconState: 12 } in Casablanca, { ColorizationMode: 0, IconState: 0, SpectatorIconState: 0 } in Havana, PVZGW1, Warsaw, { ColorizationMode: 0, IconState: 0, SpectatorIconState: 13 } in Tunguska.<br/>
		/// </remarks>
		IBFUIColorizationData ColorizationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
