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
	/// SupplySphereProjectileInteractionData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ISupplySphereProjectileInteractionData :
		IInteractionData
	{
		/// <remarks>
		/// InteractionDuration: 'PlatformFloat' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Default: 0.0, PC: 0.0, PS4: 0.0, XB1: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IPlatformFloat InteractionDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
