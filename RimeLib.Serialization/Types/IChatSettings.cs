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
	/// ChatSettings, declared in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "ChatSettings" in Whiteshark.<br/>
	/// </remarks>
	public interface IChatSettings :
		ISystemSettings,
		IAsset
	{
		/// <summary>
		/// The type of ChatSettings.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ChatChannelType&gt;: 'ChatChannelType[]' from Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<ChatChannelType>, IList<int>);

		/// <remarks>
		/// Channels: 'ChatChannelType[]' in Casablanca, Glacier, Havana, Kingston, NFS12, PVZGW1, Tunguska, Venice, Warsaw, 'Int32[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntiSpam: 'AntiSpamConfig' in Casablanca, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Havana, Kingston, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw, Blittable | Homogeneous in Incom, Walrus, Blittable in Whiteshark.<br/>
		/// Default: { DetectionInterval: 6.0, DetectionIntervalMaxMessageCount: 6, ServerSideMessageCountTolerance: 1, SecondsBlocked: 30, ServerSideSecondsBlockedTolerance: 3, NotificationSid: "You are spamming too much! Blocked for #SEC# seconds!", StillBlockedSid: "You are still blocked for spamming, #SEC# seconds remain until you will be permitted to chat.", WarningSound: null } in Casablanca, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw, { StillBlockedSid: "You are still blocked for spamming, #SEC# seconds remain until you will be permitted to chat.", WarningSound: null, NotificationSid: "You are spamming too much! Blocked for #SEC# seconds!", DetectionInterval: 6.0, ServerSideSecondsBlockedTolerance: 3, ServerSideMessageCountTolerance: 1, DetectionIntervalMaxMessageCount: 6, SecondsBlocked: 30 } in Glacier, { DetectionInterval: 6.0, DetectionIntervalMaxMessageCount: 6, ServerSideMessageCountTolerance: 1, SecondsBlocked: 30, ServerSideSecondsBlockedTolerance: 3 } in Incom, Walrus, Whiteshark, { StillBlockedSid: "You are still blocked for spamming, #SEC# seconds remain until you will be permitted to chat.", NotificationSid: "You are spamming too much! Blocked for #SEC# seconds!", WarningSound: null, DetectionInterval: 6.0, SecondsBlocked: 30, DetectionIntervalMaxMessageCount: 6, ServerSideMessageCountTolerance: 1, ServerSideSecondsBlockedTolerance: 3 } in Kingston.<br/>
		/// </remarks>
		IAntiSpamConfig AntiSpam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendBackMessagesToSender: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SendBackMessagesToSender
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
