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
	/// CapricaSettings, declared in Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ICapricaSettings :
		ISystemSettings
	{
		/// <remarks>
		/// KafkaClientName: 'CString' in Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Madden25, Talladega, none in Madden26.<br/>
		/// Default: "game" in Madden26.<br/>
		/// </remarks>
		string KafkaClientName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KafkaHost: 'CString' in Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Madden25, Talladega, none in Madden26.<br/>
		/// Default: "localhost" in Madden26.<br/>
		/// </remarks>
		string KafkaHost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KafkaMaxMessageLength: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 262144 in Madden26.<br/>
		/// </remarks>
		int KafkaMaxMessageLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KafkaPort: 'Int32' in Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Talladega, Blittable in Madden26.<br/>
		/// Default: 19093 in Madden26.<br/>
		/// </remarks>
		int KafkaPort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartbeatInterval: 'Int32' in Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Talladega, Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		int HeartbeatInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SessionTimeout: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		int SessionTimeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAsserts: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 100 in Madden26.<br/>
		/// </remarks>
		int MaxAsserts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLogInterval: 'Int32' in Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Talladega, Blittable in Madden26.<br/>
		/// Default: 30 in Madden26.<br/>
		/// </remarks>
		int DefaultLogInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KafkaMaxInflightRequest: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1 in Madden26.<br/>
		/// </remarks>
		int KafkaMaxInflightRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Talladega, Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForInitMessage: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool WaitForInitMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsIdempotentEnabled: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: true in Madden26.<br/>
		/// </remarks>
		bool IsIdempotentEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegacyTelemetryStreamId: 'UInt32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 4294967295 in Madden26.<br/>
		/// </remarks>
		uint LegacyTelemetryStreamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PinTelemetryStreamId: 'UInt32' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 4294967295 in Madden26.<br/>
		/// </remarks>
		uint PinTelemetryStreamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequirePinConnection: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool RequirePinConnection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
