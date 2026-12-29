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
	/// ListenTrigger_Pass, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 69 in Madden25, 79 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerOwner: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerSide: 0 in Madden26.<br/>
	/// Default of ListenTrigger.PlayerIndex: -1 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_Pass :
		IListenTrigger
	{
		/// <remarks>
		/// PassSpeed: 'MiniGamePassSpeedEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		MiniGamePassSpeedEnum PassSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformedBy: 'TeamControlEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		TeamControlEnum PerformedBy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToPlayer: 'PlayerIndexEnum' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: -1 in Madden25.<br/>
		/// </remarks>
		PlayerIndexEnum ToPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlyForwardPass: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden25, Madden26.<br/>
		/// </remarks>
		bool OnlyForwardPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackShoulderThrow: 'OptionalBoolEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		OptionalBoolEnum BackShoulderThrow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackPylonThrow: 'OptionalBoolEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		OptionalBoolEnum BackPylonThrow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnTheRun: 'OptionalBoolEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		OptionalBoolEnum OnTheRun
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInPocket: 'OptionalBoolEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		OptionalBoolEnum IsInPocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassType: 'MiniGamePassCheckTypeEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		MiniGamePassCheckTypeEnum PassType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighAdjustment: 'OptionalBoolEnum' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		OptionalBoolEnum HighAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
