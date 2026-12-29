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
	/// VehicleHudDataComponentData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IVehicleHudDataComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// InteractionOffset: 'Vec3' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec3 InteractionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionPromptSid: 'LocalizedStringId' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ILocalizedStringId? InteractionPromptSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
