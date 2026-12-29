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
	/// NetObjectSystemSettings, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface INetObjectSystemSettings :
		IDataContainer
	{
		/// <summary>
		/// The type of NetObjectSystemSettings.DefaultDynamicPriorityMethod, which differs between games.
		/// </summary>
		/// <remarks>
		/// NetObjectPriorityMethod: 'NetObjectPriorityMethod' from Casablanca, Contact, PVZGW3, Roboto.<br/>
		/// int: 'Int32' from Incom, Walrus.<br/>
		/// </remarks>
		public union DefaultDynamicPriorityMethodUnion(NetObjectPriorityMethod, int);

		/// <summary>
		/// The type of NetObjectSystemSettings.DefaultFilterMethod, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Walrus.<br/>
		/// NetObjectFilterMethod: 'NetObjectFilterMethod' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union DefaultFilterMethodUnion(int, NetObjectFilterMethod);

		/// <remarks>
		/// Debug: 'NetObjectSystemDebugSettings' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { FragmentationDebug: { ForceSupportByName: "", AlternativeRemainingPacketBitCount: 0, ForceSupportByIndex: 0, Enabled: false }, NetStateLogInterval: 0, IncomingReplicationStatusReportFilter: "", ReportReplicationWarningsAfterFrames: 30, IncomingReplicationStatusReportMaxDelta: 2.0, IncomingReplicationStatusReportViewDistance: 1000.0, InitialGraceTimeInFrames: 250, EnableIncomingReplicationStatusReport: false, WarnOnMissingInitDependency: true, EnableReplicationWarnings: true, OutputObjectProtocols: false, IncomingReplicationStatusReportDrawName: true, IncomingReplicationStatusReportIncludeNonSpatial: false, WarnOnWaitingForCreationAck: true, IncomingReplicationStatusReportIncludeSpatial: true, WarnOnNoStateCanBeSent: true, WarnOnTooLargeNetObject: true, IncomingReplicationStatusReportIncludeStatic: false } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, { ReportReplicationWarningsAfterFrames: 20, EnableReplicationWarnings: true } in Casablanca, { FragmentationDebug: { ForceSupportByName: "", AlternativeRemainingPacketBitCount: 0, ForceSupportByIndex: 0, Enabled: false }, NetStateLogInterval: 0, IncomingReplicationStatusReportFilter: "", LargeNetObject: { LargeObjectMode: 1, LargeObjectLimitBits: 4096, WillNeverFitMode: 3, RequiresFragmentationMode: 1, StreamHeadroomBitsForIdentifyingLargeNetObjects: 152, LargeObjectLimitInProcessBits: 262144, SkipIfBitstreamVerificationEnabled: true, SkipRepeatOverflownObjectTypes: true, SkipRepeatLargeObjectTypes: true, Enabled: true }, NetObjectOverflow: { PrioBucketCritical: 1.5, PrioBucketHigh: 1.2, AdHocTableEnabled: false }, IncomingReplicationStatusReportMaxDelta: 2.0, InitialGraceTimeInFrames: 250, IncomingReplicationStatusReportViewDistance: 1000.0, ReportReplicationWarningsAfterFrames: 30, WarnOnWaitingForCreationAck: true, ValidateNetStates: true, EnableReplicationWarnings: true, IncomingReplicationStatusReportIncludeStatic: false, WarnOnNoStateCanBeSent: true, IncomingReplicationStatusReportDrawName: true, IncomingReplicationStatusReportIncludeNonSpatial: false, WarnOnMissingInitDependency: true, IncomingReplicationStatusReportIncludeSpatial: true, OutputObjectProtocols: false, WarnOnTooLargeNetObject: true, EnableIncomingReplicationStatusReport: false, EnableLiveEditFragmentation: true } in Dingo, { FragmentationDebug: { ForceSupportByName: "", AlternativeRemainingPacketBitCount: 0, ForceSupportByIndex: 0, Enabled: false }, IncomingReplicationStatusReportFilter: "", NetStateLogInterval: 0, LargeNetObject: { WillNeverFitMode: 3, LargeObjectLimitInProcessBits: 262144, RequiresFragmentationMode: 1, LargeObjectMode: 1, LargeObjectLimitBits: 4096, StreamHeadroomBitsForIdentifyingLargeNetObjects: 152, SkipRepeatLargeObjectTypes: true, SkipIfBitstreamVerificationEnabled: true, Enabled: true, SkipRepeatOverflownObjectTypes: true }, NetObjectOverflow: { PrioBucketCritical: 1.5, PrioBucketHigh: 1.2, AdHocTableEnabled: false }, InitialGraceTimeInFrames: 250, ReportReplicationWarningsAfterFrames: 30, IncomingReplicationStatusReportViewDistance: 1000.0, IncomingReplicationStatusReportMaxDelta: 2.0, IncomingReplicationStatusReportIncludeStatic: false, ValidateNetStates: true, EnableReplicationWarnings: true, WarnOnTooLargeNetObject: true, IncomingReplicationStatusReportIncludeNonSpatial: false, WarnOnMissingInitDependency: true, OutputObjectProtocols: false, WarnOnWaitingForCreationAck: true, WarnOnNoStateCanBeSent: true, EnableLiveEditFragmentation: true, IncomingReplicationStatusReportDrawName: true, EnableIncomingReplicationStatusReport: false, IncomingReplicationStatusReportIncludeSpatial: true } in Dingo_1.0.32.5, { FragmentationDebug: { ForceSupportByName: "", AlternativeRemainingPacketBitCount: 0, ForceSupportByIndex: 0, Enabled: false }, NetStateLogInterval: 0, IncomingReplicationStatusReportFilter: "", LargeNetObject: { LargeObjectLimitBits: 4096, LargeObjectLimitInProcessBits: 262144, WillNeverFitMode: 3, LargeObjectMode: 1, StreamHeadroomBitsForIdentifyingLargeNetObjects: 152, RequiresFragmentationMode: 1, SkipRepeatLargeObjectTypes: true, SkipRepeatOverflownObjectTypes: true, Enabled: true, SkipIfBitstreamVerificationEnabled: true }, NetObjectOverflow: { PrioBucketHigh: 1.2, PrioBucketCritical: 1.5, AdHocTableEnabled: false }, InitialGraceTimeInFrames: 250, ReportReplicationWarningsAfterFrames: 30, IncomingReplicationStatusReportViewDistance: 1000.0, IncomingReplicationStatusReportMaxDelta: 2.0, EnableIncomingReplicationStatusReport: false, IncomingReplicationStatusReportIncludeStatic: false, ValidateNetStates: true, EnableReplicationWarnings: true, IncomingReplicationStatusReportIncludeNonSpatial: false, WarnOnMissingInitDependency: true, EnableLiveEditFragmentation: true, IncomingReplicationStatusReportIncludeSpatial: true, WarnOnNoStateCanBeSent: true, WarnOnTooLargeNetObject: true, IncomingReplicationStatusReportDrawName: true, WarnOnWaitingForCreationAck: true, OutputObjectProtocols: false } in Glacier, { IncomingReplicationStatusReportMaxDelta: 2.0, IncomingReplicationStatusReportFilter: "", InitialGraceTimeInFrames: 250, ReportReplicationWarningsAfterFrames: 30, EnableReplicationWarnings: true, EnableIncomingReplicationStatusReport: false, IncomingReplicationStatusReportIncludeSpatial: true, IncomingReplicationStatusReportIncludeStatic: false, IncomingReplicationStatusReportIncludeNonSpatial: false, IncomingReplicationStatusReportDrawName: true, OutputObjectProtocols: false, WarnOnMissingInitDependency: true, WarnOnTooLargeNetObject: true, WarnOnNoStateCanBeSent: true, WarnOnWaitingForCreationAck: true } in Incom, Walrus, { FragmentationDebug: { ForceSupportByName: "", AlternativeRemainingPacketBitCount: 0, ForceSupportByIndex: 0, Enabled: false }, NetStateLogInterval: 0, IncomingReplicationStatusReportFilter: "", InitialGraceTimeInFrames: 250, IncomingReplicationStatusReportMaxDelta: 2.0, IncomingReplicationStatusReportViewDistance: 1000.0, ReportReplicationWarningsAfterFrames: 30, WarnOnNoStateCanBeSent: true, IncomingReplicationStatusReportIncludeStatic: false, IncomingReplicationStatusReportIncludeNonSpatial: false, WarnOnTooLargeNetObject: true, EnableReplicationWarnings: true, WarnOnMissingInitDependency: true, IncomingReplicationStatusReportDrawName: true, WarnOnWaitingForCreationAck: true, OutputObjectProtocols: false, IncomingReplicationStatusReportIncludeSpatial: true, EnableIncomingReplicationStatusReport: false } in Morrison, { IncomingReplicationStatusReportViewDistance: 1000.0, IncomingReplicationStatusReportMaxDelta: 2.0, IncomingReplicationStatusReportFilter: "", ReportReplicationWarningsAfterFrames: 30, InitialGraceTimeInFrames: 250, IncomingReplicationStatusReportIncludeStatic: false, IncomingReplicationStatusReportIncludeNonSpatial: false, OutputObjectProtocols: false, IncomingReplicationStatusReportIncludeSpatial: true, EnableIncomingReplicationStatusReport: false, WarnOnMissingInitDependency: true, EnableReplicationWarnings: true, IncomingReplicationStatusReportDrawName: true, WarnOnNoStateCanBeSent: true, WarnOnTooLargeNetObject: true, WarnOnWaitingForCreationAck: true } in PVZGW3, { IncomingReplicationStatusReportFilter: "", ReportReplicationWarningsAfterFrames: 30, IncomingReplicationStatusReportViewDistance: 1000.0, InitialGraceTimeInFrames: 250, IncomingReplicationStatusReportMaxDelta: 2.0, IncomingReplicationStatusReportIncludeStatic: false, EnableReplicationWarnings: true, WarnOnMissingInitDependency: true, IncomingReplicationStatusReportIncludeSpatial: true, WarnOnWaitingForCreationAck: true, IncomingReplicationStatusReportDrawName: true, OutputObjectProtocols: false, WarnOnNoStateCanBeSent: true, IncomingReplicationStatusReportIncludeNonSpatial: false, WarnOnTooLargeNetObject: true, EnableIncomingReplicationStatusReport: false } in Roboto, { FragmentationDebug: { ForceSupportByName: "", AlternativeRemainingPacketBitCount: 0, ForceSupportByIndex: 0, Enabled: false }, IncomingReplicationStatusReportFilter: "", ReportReplicationWarningsAfterFrames: 30, IncomingReplicationStatusReportMaxDelta: 2.0, IncomingReplicationStatusReportViewDistance: 1000.0, InitialGraceTimeInFrames: 250, OutputObjectProtocols: false, EnableIncomingReplicationStatusReport: false, EnableReplicationWarnings: true, IncomingReplicationStatusReportDrawName: true, WarnOnNoStateCanBeSent: true, IncomingReplicationStatusReportIncludeNonSpatial: false, IncomingReplicationStatusReportIncludeStatic: false, WarnOnWaitingForCreationAck: true, WarnOnTooLargeNetObject: true, WarnOnMissingInitDependency: true, IncomingReplicationStatusReportIncludeSpatial: true } in Talladega.<br/>
		/// </remarks>
		INetObjectSystemDebugSettings Debug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StandardProximitySettings: 'StandardProximityFunctionSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { MaxCameraFovDegrees: 50.0, MaxFrequencyFactorRadius: 150.0, MinFrequencyFactor: 0.2, CameraFovBiasDegrees: 10.0, MaxFrequencyFactorConeRadius: 15.0, MinCameraFovDegrees: 20.0, MaxFrequencyFactor: 1.0, MinFrequencyFactorRadius: 500.0, MinConeFrequencyFactor: 0.25 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { MinFrequencyFactorRadius: 500.0, MinFrequencyFactor: 0.2, MaxFrequencyFactorConeRadius: 15.0, MinConeFrequencyFactor: 0.25, MaxFrequencyFactorRadius: 150.0, MaxCameraFovDegrees: 50.0, MaxFrequencyFactor: 1.0, CameraFovBiasDegrees: 10.0, MinCameraFovDegrees: 20.0 } in Dingo, { MaxFrequencyFactorConeRadius: 15.0, MaxFrequencyFactor: 1.0, MaxFrequencyFactorRadius: 150.0, MinConeFrequencyFactor: 0.25, CameraFovBiasDegrees: 10.0, MinFrequencyFactor: 0.2, MinCameraFovDegrees: 20.0, MinFrequencyFactorRadius: 500.0, MaxCameraFovDegrees: 50.0 } in Dingo_1.0.32.5, { CameraFovBiasDegrees: 10.0, MinFrequencyFactor: 0.2, MaxFrequencyFactor: 1.0, MaxFrequencyFactorRadius: 150.0, MinCameraFovDegrees: 20.0, MaxCameraFovDegrees: 50.0, MinConeFrequencyFactor: 0.25, MinFrequencyFactorRadius: 500.0, MaxFrequencyFactorConeRadius: 15.0 } in Glacier, { MaxCameraFovDegrees: 50.0, MinCameraFovDegrees: 20.0, CameraFovBiasDegrees: 10.0, MaxFrequencyFactorConeRadius: 15.0, MaxFrequencyFactor: 1.0, MaxFrequencyFactorRadius: 150.0, MinFrequencyFactorRadius: 500.0, MinConeFrequencyFactor: 0.25, MinFrequencyFactor: 0.2 } in Morrison.<br/>
		/// </remarks>
		IStandardProximityFunctionSettings StandardProximitySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaCompressionSettings: 'DeltaCompressionSettings' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { BaselineReuseCount: 10, IsEnabled: true, ShareBaselinesAcrossConnections: true, AllowParallelStateSerialization: true } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, { IsEnabled: false } in Casablanca, { BaselineReuseCount: 10, ShareBaselinesAcrossConnections: true, IsEnabled: true, AllowParallelStateSerialization: true } in Dingo, { BaselineReuseCount: 10, ShareBaselinesAcrossConnections: true, AllowParallelStateSerialization: true, IsEnabled: true } in Dingo_1.0.32.5, Morrison, { BaselineReuseCount: 10, AllowParallelStateSerialization: true, IsEnabled: true, ShareBaselinesAcrossConnections: true } in Glacier, { BaselineReuseCount: 10, IsEnabled: false, ShareBaselinesAcrossConnections: true } in Incom, Walrus, { BaselineReuseCount: 10, IsEnabled: true, ShareBaselinesAcrossConnections: true } in PVZGW3, Talladega, { BaselineReuseCount: 10, ShareBaselinesAcrossConnections: true, IsEnabled: true } in Roboto.<br/>
		/// </remarks>
		IDeltaCompressionSettings DeltaCompressionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicationPrioritySettings: 'ReplicationPrioritySettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { MinimumPriorityToReplicate: 1.0, StaticNetObjectPriority: 100000.0 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { StaticNetObjectPriority: 100000.0, MinimumPriorityToReplicate: 1.0 } in Glacier, Morrison.<br/>
		/// </remarks>
		IReplicationPrioritySettings ReplicationPrioritySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRemoteAuthorityNetObjectCount: 'UInt32' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint MaxRemoteAuthorityNetObjectCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNetObjectCount: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 8192 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint MaxNetObjectCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxStaticNetObjectCount: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 8192 in Contact.<br/>
		/// </remarks>
		uint MaxStaticNetObjectCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerInterpolationPooledBufferSize: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 4096 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint ServerInterpolationPooledBufferSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxClientConnectionCount: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		uint MaxClientConnectionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCorrectionStateSize: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 32000 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint MaxCorrectionStateSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultProximityMethod: 'NetObjectProximityMethod' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 290460815 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		NetObjectProximityMethod DefaultProximityMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxServerConnectionCount: 'UInt32' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 64 in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 100 in FC26.<br/>
		/// </remarks>
		uint MaxServerConnectionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientInterpolationPooledBufferSize: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 32768 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint ClientInterpolationPooledBufferSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetArrayEditorSanityCheck: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool NetArrayEditorSanityCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLegacyInterpolation: 'Boolean' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison.<br/>
		/// Default: true in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		bool UseLegacyInterpolation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InProcReplicationEnabled: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool InProcReplicationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDynamicPriorityMethod: 'NetObjectPriorityMethod' in Casablanca, Contact, PVZGW3, Roboto, 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 2 in Casablanca, Contact, 800242152 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		DefaultDynamicPriorityMethodUnion DefaultDynamicPriorityMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrioritySettings: 'NetObjectPrioritySettings' in Casablanca, Contact, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, Blittable in Contact.<br/>
		/// Default: { MinFrequencyFactor: 0.2, MaxFrequencyFactor: 1.0, MinFrequencyFactorRadius: 500.0, MaxFrequencyFactorRadius: 150.0, MaxFrequencyFactorConeRadius: 15.0, MinConeFrequencyFactor: 0.25, CameraFovBiasDegrees: 10.0, MaxCameraFovDegrees: 50.0, MinCameraFovDegrees: 20.0 } in Casablanca, Contact, Incom, Walrus, { MaxFrequencyFactor: 1.0, MinFrequencyFactorRadius: 500.0, CameraFovBiasDegrees: 10.0, MinFrequencyFactor: 0.2, MaxFrequencyFactorRadius: 150.0, MaxFrequencyFactorConeRadius: 15.0, MinConeFrequencyFactor: 0.25, MaxCameraFovDegrees: 50.0, MinCameraFovDegrees: 20.0 } in PVZGW3, { CameraFovBiasDegrees: 10.0, MinConeFrequencyFactor: 0.25, MinFrequencyFactorRadius: 500.0, MaxFrequencyFactor: 1.0, MaxFrequencyFactorConeRadius: 15.0, MinCameraFovDegrees: 20.0, MaxFrequencyFactorRadius: 150.0, MaxCameraFovDegrees: 50.0, MinFrequencyFactor: 0.2 } in Roboto.<br/>
		/// </remarks>
		INetObjectPrioritySettings PrioritySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultFilterMethod: 'Int32' in Casablanca, Incom, Walrus, 'NetObjectFilterMethod' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 262614181 in Casablanca, Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		DefaultFilterMethodUnion DefaultFilterMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationSettings: 'NetObjectSystemInterpolationSettings' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { NetObjectStateCacheInitialSizeBytes: 128, NetObjectStateCacheInitialAlignmentBytes: 16, NetObjectStateCacheInitialCount: 4000, NetObjectStateCacheMaxCapacityBytes: 1000000, EnableNetObjectStateCache: false } in Dingo, { NetObjectStateCacheMaxCapacityBytes: 1000000, NetObjectStateCacheInitialAlignmentBytes: 16, NetObjectStateCacheInitialCount: 4000, NetObjectStateCacheInitialSizeBytes: 128, EnableNetObjectStateCache: false } in Dingo_1.0.32.5, { NetObjectStateCacheMaxCapacityBytes: 1000000, NetObjectStateCacheInitialCount: 4000, NetObjectStateCacheInitialSizeBytes: 128, NetObjectStateCacheInitialAlignmentBytes: 16, EnableNetObjectStateCache: false } in Glacier.<br/>
		/// </remarks>
		INetObjectSystemInterpolationSettings InterpolationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreSerializationSettings: 'PreSerializationSettings' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Default: { BufferSize: 1024, RedundancyCount: 4, NetStatsMaxCount: 8192, Enable: false, SupportNetStats: true } in Dingo, { RedundancyCount: 4, BufferSize: 1024, NetStatsMaxCount: 8192, SupportNetStats: true, Enable: false } in Dingo_1.0.32.5, { NetStatsMaxCount: 8192, BufferSize: 1024, RedundancyCount: 4, SupportNetStats: true, Enable: false } in FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		IPreSerializationSettings PreSerializationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultProximityValue: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		float DefaultProximityValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultObjectNudgeCalculator: 'ObjectNudgeCalculator' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1647571227 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		ObjectNudgeCalculator DefaultObjectNudgeCalculator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationMode: 'NetObjectInterpolationMode' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		NetObjectInterpolationMode InterpolationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableParallelProximityCalculation: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Kingston, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26.<br/>
		/// </remarks>
		bool EnableParallelProximityCalculation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseProximityWhenPrioritizing: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool UseProximityWhenPrioritizing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableStreamManagerInterleaving: 'Boolean' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		bool EnableStreamManagerInterleaving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InProcBufferSize: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 131072 in Incom, Walrus.<br/>
		/// </remarks>
		uint InProcBufferSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameViewInProcBufferSize: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1048576 in Incom, Walrus.<br/>
		/// </remarks>
		uint GameViewInProcBufferSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
