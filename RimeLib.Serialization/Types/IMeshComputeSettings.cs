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
	/// MeshComputeSettings, declared in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IMeshComputeSettings :
		IDataContainer
	{
		/// <remarks>
		/// FacingFactorMaxScreenArea: 'Float32' in Beyond, Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur.<br/>
		/// Default: 350.0 in Beyond, Excalibur.<br/>
		/// </remarks>
		float FacingFactorMaxScreenArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputBufferGrowthVertexCount: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 100000 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint OutputBufferGrowthVertexCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeformerUpdateParallelChunkSize: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		uint DeformerUpdateParallelChunkSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacingFactor: 'Float32' in Beyond, Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur.<br/>
		/// Default: 0.6 in Beyond, Excalibur.<br/>
		/// </remarks>
		float FacingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransientBufferSize: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10485760 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, PVZGW3, Roboto, Talladega, 1048576 in Incom, Morrison, Walrus, 18728640 in Madden25.<br/>
		/// </remarks>
		uint TransientBufferSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputBufferMaxSize: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10485760 in Beyond, Excalibur, FC26, Glacier, Kingston, PVZGW3, Roboto, Talladega, 15728640 in FC25, 29214400 in Madden25, 1048576 in Morrison.<br/>
		/// </remarks>
		uint OutputBufferMaxSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidateShaderLogSize: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1024 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint ValidateShaderLogSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeformerMaxJobs: 'Int32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		int DeformerMaxJobs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeformerOffscreenPenalty: 'Float32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.5 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		float DeformerOffscreenPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlappedDispatchesEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool OverlappedDispatchesEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmartComputeBarrierEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool SmartComputeBarrierEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawDebugEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool DrawDebugEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidateShaderEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool ValidateShaderEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacingFactorEnabled: 'Boolean' in Beyond, Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur.<br/>
		/// Default: false in Beyond, Excalibur.<br/>
		/// </remarks>
		bool FacingFactorEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BatchedDispatchesEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool BatchedDispatchesEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrawEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool DrawEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssertOnMemoryLimitReached: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool AssertOnMemoryLimitReached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggressiveSchedulerEnabled: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool AggressiveSchedulerEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeformerMaxGraphsPending: 'Int32' in FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 128 in FC25, FC26, Glacier, Kingston, Madden25, 64 in Morrison.<br/>
		/// </remarks>
		int DeformerMaxGraphsPending
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GpuComputeEnable: 'Boolean' in FC25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25.<br/>
		/// Default: true in FC25.<br/>
		/// </remarks>
		bool GpuComputeEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshComputeModuleEnable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool MeshComputeModuleEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputBufferMaxVertexCount: 'UInt32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1048576 in Incom, Walrus.<br/>
		/// </remarks>
		uint OutputBufferMaxVertexCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispatchScheduler: 'Int32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 2 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		int DispatchScheduler
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimitViewTypes: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool LimitViewTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideForceLod5Bit: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OverrideForceLod5Bit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideForceLod4Bit: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OverrideForceLod4Bit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideForceLod1Bit: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OverrideForceLod1Bit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideForceLod0Bit: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OverrideForceLod0Bit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideForceLod2Bit: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OverrideForceLod2Bit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideForceLod3Bit: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool OverrideForceLod3Bit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsyncComputeEnabled: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool AsyncComputeEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
