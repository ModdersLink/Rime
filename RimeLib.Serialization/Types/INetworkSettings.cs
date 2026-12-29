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
	/// NetworkSettings, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface INetworkSettings :
		ISystemSettings,
		IDataContainer
	{
		/// <remarks>
		/// ClientConnectionDebugFilePrefix: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ClientConnectionDebugFilePrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TitleId: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "0x00000000" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string TitleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerConnectionDebugFilePrefix: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ServerConnectionDebugFilePrefix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerAddress: 'CString' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string ServerAddress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerPort: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 25200 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ServerPort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PacketLossLogInterval: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PacketLossLogInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectTimeout: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 15.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark, 5.0 in Jupiter, NFS12, Venice.<br/>
		/// </remarks>
		float ConnectTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientPort: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 25100 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ClientPort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInProcessFrameSize: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 131072 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		uint MaxInProcessFrameSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxServerFrameSize: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 65536 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint MaxServerFrameSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxClientCount: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 68 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 64 in NFS12.<br/>
		/// </remarks>
		uint MaxClientCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProtocolVersion: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, AlwaysPersist | Blittable | Exposed | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ProtocolVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxMessagesPerNetworkFrame: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 15 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint MaxMessagesPerNetworkFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistentLocalPlayersMask: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW2, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, Roboto, Walrus.<br/>
		/// </remarks>
		uint PersistentLocalPlayersMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVoipPeers: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 30 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		uint MaxVoipPeers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxGhostCount: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 8192 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint MaxGhostCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerMaxMessagesPerNetworkFrame: 'UInt32' in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Madden26.<br/>
		/// Default: 63 in Beyond, Excalibur, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint SinglePlayerMaxMessagesPerNetworkFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredLocalPlayersMask: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW2, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, Roboto, Walrus.<br/>
		/// </remarks>
		uint DesiredLocalPlayersMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidLocalPlayersMask: 'UInt32' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW2, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW2, Roboto, Walrus.<br/>
		/// </remarks>
		uint ValidLocalPlayersMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxClientToServerGhostCount: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 8 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint MaxClientToServerGhostCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxClientFrameSize: 'UInt32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2048 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint MaxClientFrameSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFrameManager: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseFrameManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeSyncEnabled: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool TimeSyncEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MLUREnabled: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW2, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Walrus, true in PVZGW2.<br/>
		/// </remarks>
		bool MLUREnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncrementServerPortOnFail: 'Boolean' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool IncrementServerPortOnFail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GhostReserveAfterDeleteCount: 'UInt32' in Casablanca, Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 1024 in Casablanca, Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint GhostReserveAfterDeleteCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientToServerGhostReserveAfterDeleteCount: 'UInt32' in Casablanca, Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 2 in Casablanca, Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		uint ClientToServerGhostReserveAfterDeleteCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumVoipPeers: 'UInt32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 20 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		uint MaxNumVoipPeers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XlspAddress: 'CString' in Casablanca, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string XlspAddress
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerTimeNudgeGhostFrequencyFactor: 'Float32' in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float SinglePlayerTimeNudgeGhostFrequencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerTimeNudgeBias: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.06667 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0.0 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float SinglePlayerTimeNudgeBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerTimeNudge: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0.06667 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float SinglePlayerTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketTimeNudgeGhostFrequencyFactor: 'Float32' in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float MemorySocketTimeNudgeGhostFrequencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketTimeNudgeBias: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.01 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0.0 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float MemorySocketTimeNudgeBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketTimeNudge: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.1 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0.06667 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float MemorySocketTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalHostTimeNudgeGhostFrequencyFactor: 'Float32' in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float LocalHostTimeNudgeGhostFrequencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalHostTimeNudgeBias: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.01 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0.0 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float LocalHostTimeNudgeBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalHostTimeNudge: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.1 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0.06667 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float LocalHostTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTimeNudgeGhostFrequencyFactor: 'Float32' in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		float DefaultTimeNudgeGhostFrequencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTimeNudgeBias: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, PVZGW3, Roboto, Tunguska, Walrus, 0.01 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float DefaultTimeNudgeBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTimeNudge: 'Float32' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.1667 in Casablanca, Contact, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark, 0.0 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float DefaultTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLocalPlayerCount: 'UInt32' in Casablanca, Genesis, PVZGW1, Pamplona, Tunguska, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Genesis, PVZGW1, Pamplona, Tunguska, Whiteshark.<br/>
		/// Default: 1 in Casablanca, Genesis, PVZGW1, Pamplona, Tunguska, Whiteshark.<br/>
		/// </remarks>
		uint MaxLocalPlayerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHighFrequency: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 30.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float DefaultHighFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TunnelSocketBuffSizeKb: 'UInt32' in Casablanca, Havana, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska.<br/>
		/// Default: 1024 in Casablanca, Havana, Tunguska.<br/>
		/// </remarks>
		uint TunnelSocketBuffSizeKb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxLatencyForDamageResendMs: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 50 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int MaxLatencyForDamageResendMs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerAutomaticTimeNudge: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SinglePlayerAutomaticTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketAutomaticTimeNudge: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool MemorySocketAutomaticTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalHostAutomaticTimeNudge: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool LocalHostAutomaticTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAutomaticTimeNudge: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool DefaultAutomaticTimeNudge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseKeepConnectionAliveThread: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseKeepConnectionAliveThread
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerTimeNudgeSmoothingTime: 'Float32' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 0.001 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float SinglePlayerTimeNudgeSmoothingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerLatencyFactor: 'Float32' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: 1.0 in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		float SinglePlayerLatencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketTimeNudgeSmoothingTime: 'Float32' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 0.001 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float MemorySocketTimeNudgeSmoothingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketLatencyFactor: 'Float32' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: 1.0 in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		float MemorySocketLatencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalHostTimeNudgeSmoothingTime: 'Float32' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 0.001 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float LocalHostTimeNudgeSmoothingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalHostLatencyFactor: 'Float32' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: 1.0 in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		float LocalHostLatencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTimeNudgeSmoothingTime: 'Float32' in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: 0.001 in Contact, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		float DefaultTimeNudgeSmoothingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLatencyFactor: 'Float32' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: 1.0 in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		float DefaultLatencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SinglePlayerUserFrequencyFactorOverride: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: false in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		bool SinglePlayerUserFrequencyFactorOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemorySocketUserFrequencyFactorOverride: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: false in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		bool MemorySocketUserFrequencyFactorOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalHostUserFrequencyFactorOverride: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: false in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		bool LocalHostUserFrequencyFactorOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultUserFrequencyFactorOverride: 'Boolean' in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// Default: true in Contact, Genesis, PVZGW2, Pamplona.<br/>
		/// </remarks>
		bool DefaultUserFrequencyFactorOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgeGhostFrequencyFactor: 'Float32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 1.0 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw, 0.0 in NFS12.<br/>
		/// </remarks>
		float TimeNudgeGhostFrequencyFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeNudgeBias: 'Float32' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: 0.01 in DAI, Jupiter, PVZGW1, Venice, 0.0 in Havana, NFS12, Warsaw.<br/>
		/// </remarks>
		float TimeNudgeBias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeSyncTickDelta: 'UInt32' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		uint TimeSyncTickDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUnlimitedInProcRates: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool UseUnlimitedInProcRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseInProcFrameSizes: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool UseInProcFrameSizes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDeltaCompression: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool EnableDeltaCompression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientTunnelSocketRecvBufSize: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint ClientTunnelSocketRecvBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientTunnelSocketSendBufSize: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		uint ClientTunnelSocketSendBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerTunnelSocketRecvBufSize: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 524288 in Genesis.<br/>
		/// </remarks>
		uint ServerTunnelSocketRecvBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerTunnelSocketSendBufSize: 'UInt32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 524288 in Genesis.<br/>
		/// </remarks>
		uint ServerTunnelSocketSendBufSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideProtocolVersion: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint OverrideProtocolVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BatchedSinglestep: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool BatchedSinglestep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
