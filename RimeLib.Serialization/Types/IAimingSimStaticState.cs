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
	/// AimingSimStaticState, declared in Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, Kingston, Blittable | Homogeneous | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IAimingSimStaticState
	{
		/// <summary>
		/// The type of AimingSimStaticState.YawInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union YawInputActionUnion(EntryInputAction, int);

		/// <summary>
		/// The type of AimingSimStaticState.PitchInputAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union PitchInputActionUnion(EntryInputAction, int);

		/// <remarks>
		/// LocalPlayerId: 'LocalPlayerId' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		LocalPlayerId LocalPlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2c8333b6: 'EntryInputAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -442021152 in Glacier.<br/>
		/// </remarks>
		EntryInputAction _field_0x2c8333b6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xca2ca831: 'EntryInputAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -442021152 in Glacier.<br/>
		/// </remarks>
		EntryInputAction _field_0xca2ca831
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawInputAction: 'EntryInputAction' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: -442021152 in Glacier, Kingston, 0 in Incom, Walrus.<br/>
		/// </remarks>
		YawInputActionUnion YawInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchInputAction: 'EntryInputAction' in Glacier, Kingston, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: -442021152 in Glacier, Kingston, 0 in Incom, Walrus.<br/>
		/// </remarks>
		PitchInputActionUnion PitchInputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
