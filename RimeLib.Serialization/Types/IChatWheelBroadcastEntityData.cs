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
	/// ChatWheelBroadcastEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IChatWheelBroadcastEntityData :
		IBaseBroadcastEntityData,
		IEntityData
	{
		/// <summary>
		/// The type of ChatWheelBroadcastEntityData.PenaltyTimeoutIncrement, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Excalibur.<br/>
		/// double: 'Float64' from Roboto.<br/>
		/// </remarks>
		public union PenaltyTimeoutIncrementUnion(float, double);

		/// <summary>
		/// The type of ChatWheelBroadcastEntityData.ConsecutiveMessagesThreshold, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Excalibur.<br/>
		/// uint: 'UInt32' from Roboto.<br/>
		/// </remarks>
		public union ConsecutiveMessagesThresholdUnion(int, uint);

		/// <summary>
		/// The type of ChatWheelBroadcastEntityData.TimeThreshold, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Excalibur.<br/>
		/// double: 'Float64' from Roboto.<br/>
		/// </remarks>
		public union TimeThresholdUnion(float, double);

		/// <summary>
		/// The type of ChatWheelBroadcastEntityData.MaxPenaltyTimeout, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Excalibur.<br/>
		/// double: 'Float64' from Roboto.<br/>
		/// </remarks>
		public union MaxPenaltyTimeoutUnion(float, double);

		/// <remarks>
		/// PenaltyTimeoutIncrement: 'Float32' in Excalibur, 'Float64' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 5.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		PenaltyTimeoutIncrementUnion PenaltyTimeoutIncrement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsecutiveMessagesThreshold: 'Int32' in Excalibur, 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 4 in Excalibur, Roboto.<br/>
		/// </remarks>
		ConsecutiveMessagesThresholdUnion ConsecutiveMessagesThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeThreshold: 'Float32' in Excalibur, 'Float64' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 5.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		TimeThresholdUnion TimeThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPenaltyTimeout: 'Float32' in Excalibur, 'Float64' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 60.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		MaxPenaltyTimeoutUnion MaxPenaltyTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Participant: 'ParticipantWrt' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IParticipantWrt? Participant
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
