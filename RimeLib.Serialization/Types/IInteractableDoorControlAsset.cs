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
	/// InteractableDoorControlAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IInteractableDoorControlAsset :
		IDoorControlAsset
	{
		/// <remarks>
		/// NormalAnimation: 'DoorAnimation' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InterpolationFunction: null, Duration: 0.0 } in Glacier.<br/>
		/// </remarks>
		IDoorAnimation NormalAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OpenDoorDelay: 'TweakableFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: 0.0 } in Glacier.<br/>
		/// </remarks>
		ITweakableFloat OpenDoorDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BargeAnimation: 'DoorAnimation' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InterpolationFunction: null, Duration: 0.0 } in Glacier.<br/>
		/// </remarks>
		IDoorAnimation BargeAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SneakAnimation: 'DoorAnimation' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { InterpolationFunction: null, Duration: 0.0 } in Glacier.<br/>
		/// </remarks>
		IDoorAnimation SneakAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BargeTrigger: 'AutoTriggerBehavior' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAutoTriggerBehavior? BargeTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractBehavior: 'NormalTriggerBehavior' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		INormalTriggerBehavior? InteractBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTriggerPeriod: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float DamageTriggerPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTriggerHealth: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float DamageTriggerHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
