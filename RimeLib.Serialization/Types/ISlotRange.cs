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
	/// SlotRange, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Havana, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISlotRange
	{
		/// <remarks>
		/// Slot: 'WeaponSlot' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 14 in Casablanca, 11 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		WeaponSlot Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRange: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: -1.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MinRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRange: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: -1.0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MaxRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFriendlyGadgets: 'Int32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int MaxFriendlyGadgets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyIfTargetInVehicle: 'CheckTargetInVehicle' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		CheckTargetInVehicle OnlyIfTargetInVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StealthState: 'StealthStateType' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		StealthStateType StealthState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyIfWeaponIsAvailable: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool OnlyIfWeaponIsAvailable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticSwitchBack: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AutomaticSwitchBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeepUntilUnavailable: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool KeepUntilUnavailable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyWhenInOpenCover: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool OnlyWhenInOpenCover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyWhenAlerted: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool OnlyWhenAlerted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Min: 'Int32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 0 in Havana, Warsaw.<br/>
		/// </remarks>
		int Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Max: 'Int32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 0 in Havana, Warsaw.<br/>
		/// </remarks>
		int Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceOnFriendliesCount: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: -1 in Whiteshark.<br/>
		/// </remarks>
		int ForceOnFriendliesCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayUntilActualSwitch: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.0 in Whiteshark.<br/>
		/// </remarks>
		float DelayUntilActualSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
