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
	/// BFUIInputModeSettings, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, ValueType in Glacier, Blittable | ValueType in Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFUIInputModeSettings
	{
		/// <remarks>
		/// TimeToHoldInputMode: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float TimeToHoldInputMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDifferenceToSwitch: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.3 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float TimeDifferenceToSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe19e2791: 'TweakableBool' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Glacier.<br/>
		/// </remarks>
		ITweakableBool _field_0xe19e2791
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9609a10d: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float _field_0x9609a10d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
