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
	/// AntiSpamConfig, declared in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Whiteshark.<br/>
	/// </remarks>
	public interface IAntiSpamConfig
	{
		/// <summary>
		/// The type of AntiSpamConfig.WarningSound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Glacier, Kingston.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union WarningSoundUnion(ISoundWaveAsset?, ISoundWaveAssetBase?, IDataContainer?);

		/// <remarks>
		/// DetectionInterval: 'Float32' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 6.0 in Casablanca, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DetectionInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectionIntervalMaxMessageCount: 'UInt32' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 6 in Casablanca, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint DetectionIntervalMaxMessageCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSideMessageCountTolerance: 'UInt32' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ServerSideMessageCountTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondsBlocked: 'UInt32' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 30 in Casablanca, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint SecondsBlocked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerSideSecondsBlockedTolerance: 'UInt32' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 3 in Casablanca, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ServerSideSecondsBlockedTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationSid: 'CString' in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "You are spamming too much! Blocked for #SEC# seconds!" in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw, "" in MOHW.<br/>
		/// </remarks>
		string NotificationSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StillBlockedSid: 'CString' in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, none in Glacier.<br/>
		/// Default: "You are still blocked for spamming, #SEC# seconds remain until you will be permitted to chat." in Casablanca, Glacier, Havana, Kingston, PVZGW1, Tunguska, Venice, Warsaw, "" in MOHW.<br/>
		/// </remarks>
		string StillBlockedSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarningSound: 'SoundWaveAsset' in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, 'SoundWaveAssetBase' in Glacier, Kingston, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		WarningSoundUnion WarningSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
