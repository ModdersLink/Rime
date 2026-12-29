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
	/// DoorBreachComponentSettingsData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IDoorBreachComponentSettingsData :
		IAsset
	{
		/// <remarks>
		/// DoorBreachBinding: 'CharacterDoorBreachBinding' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ICharacterDoorBreachBinding DoorBreachBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistModifier: 'DoorBreachAimAssistModifier' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDoorBreachAimAssistModifier AimAssistModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowRail: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowRail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
