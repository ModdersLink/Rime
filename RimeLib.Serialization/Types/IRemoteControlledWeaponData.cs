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
	/// RemoteControlledWeaponData, declared in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IRemoteControlledWeaponData :
		IBFWeaponData,
		IWeaponData
	{
		/// <summary>
		/// The type of RemoteControlledWeaponData.PitchAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union PitchActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of RemoteControlledWeaponData.YawAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union YawActionUnion(int, EntryInputAction);

		/// <remarks>
		/// SensitivityMultiplier: 'Float32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SensitivityMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAimAngle: 'Float32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 45.0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MaxAimAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPitchAngle: 'Float32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 60.0 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MaxPitchAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorrectionIntervalTicks: 'UInt32' in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 10 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		uint CorrectionIntervalTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchAction: 'Int32' in Casablanca, Havana, Tunguska, Warsaw, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: -754024050 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		PitchActionUnion PitchAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawAction: 'Int32' in Casablanca, Havana, Tunguska, Warsaw, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Kingston, Tunguska, Warsaw, Blittable in Glacier.<br/>
		/// Default: 1018573301 in Casablanca, Glacier, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// </remarks>
		YawActionUnion YawAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
