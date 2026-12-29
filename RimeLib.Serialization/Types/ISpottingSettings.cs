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
	/// SpottingSettings, declared in Glacier, Kingston, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ISpottingSettings
	{
		/// <summary>
		/// The type of SpottingSettings.SpottingConfirmCountChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachinePublicIntChannelData?&gt;: 'MotionMachinePublicIntChannelData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStatePublicIntChannelData?&gt;: 'CharacterStatePublicIntChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union SpottingConfirmCountChannelsUnion(IList<IMotionMachinePublicIntChannelData?>, IList<ICharacterStatePublicIntChannelData?>);

		/// <summary>
		/// The type of SpottingSettings.IsSpottedChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachinePublicBoolChannelData?&gt;: 'MotionMachinePublicBoolChannelData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStatePublicBoolChannelData?&gt;: 'CharacterStatePublicBoolChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union IsSpottedChannelsUnion(IList<IMotionMachinePublicBoolChannelData?>, IList<ICharacterStatePublicBoolChannelData?>);

		/// <summary>
		/// The type of SpottingSettings.IsInitialSpotterChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachinePublicBoolChannelData?&gt;: 'MotionMachinePublicBoolChannelData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStatePublicBoolChannelData?&gt;: 'CharacterStatePublicBoolChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union IsInitialSpotterChannelsUnion(IList<IMotionMachinePublicBoolChannelData?>, IList<ICharacterStatePublicBoolChannelData?>);

		/// <remarks>
		/// IsSpottedHash: 'UInt32[]' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: none in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<uint> IsSpottedHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingConfirmCountChannels: 'MotionMachinePublicIntChannelData[]' in Glacier, 'CharacterStatePublicIntChannelData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		SpottingConfirmCountChannelsUnion SpottingConfirmCountChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInitialSpotterHash: 'UInt32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> IsInitialSpotterHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSpottedChannels: 'MotionMachinePublicBoolChannelData[]' in Glacier, 'CharacterStatePublicBoolChannelData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IsSpottedChannelsUnion IsSpottedChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingConfirmCountHash: 'UInt32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> SpottingConfirmCountHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInitialSpotterChannels: 'MotionMachinePublicBoolChannelData[]' in Glacier, 'CharacterStatePublicBoolChannelData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IsInitialSpotterChannelsUnion IsInitialSpotterChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingTypeDescription: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "" in Glacier, Kingston.<br/>
		/// </remarks>
		string SpottingTypeDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpottingTypeHash: 'UInt32' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus, Whiteshark.<br/>
		/// Default: 0 in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint SpottingTypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurationModifierHash: 'UInt32' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus, Whiteshark.<br/>
		/// Default: 0 in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint DurationModifierHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfirmCountIndex: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Glacier, Kingston.<br/>
		/// </remarks>
		uint ConfirmCountIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartiallyVisibleModifier: 'Float32' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		float PartiallyVisibleModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurationModifier: 'Float32' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DurationModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkedIndex: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 4294967295 in Glacier, Kingston.<br/>
		/// </remarks>
		uint NetworkedIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabledHash: 'UInt32' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus, Whiteshark.<br/>
		/// Default: 0 in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint IsEnabledHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspotWhenDead: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool UnspotWhenDead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'Boolean' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus, Whiteshark.<br/>
		/// Default: true in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanCountAsHostileSpotting: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CanCountAsHostileSpotting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRelevantToPersistence: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsRelevantToPersistence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspotWhenPartiallyHidden: 'Boolean' in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Walrus, Whiteshark.<br/>
		/// Default: false in Glacier, Kingston, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool UnspotWhenPartiallyHidden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnspotOnSquadChange: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool UnspotOnSquadChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StackingPolicy: 'SpottingStackingPolicy' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		SpottingStackingPolicy StackingPolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExclusiveForOffline: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool ExclusiveForOffline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x16dc30a8: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x16dc30a8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GhostMask: 'UInt32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		uint GhostMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
