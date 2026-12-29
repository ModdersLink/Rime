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
	/// PresampledProbesRuntimeConfiguration, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPresampledProbesRuntimeConfiguration :
		IDataContainer
	{
		/// <summary>
		/// The type of PresampledProbesRuntimeConfiguration.Cascade3, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPresampledProbesCascadeConfiguration: 'PresampledProbesCascadeConfiguration' from Dingo, Dingo_1.0.32.5.<br/>
		/// ICascadeSettings: 'CascadeSettings' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union Cascade3Union(IPresampledProbesCascadeConfiguration, ICascadeSettings);

		/// <summary>
		/// The type of PresampledProbesRuntimeConfiguration.Cascade2, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPresampledProbesCascadeConfiguration: 'PresampledProbesCascadeConfiguration' from Dingo, Dingo_1.0.32.5.<br/>
		/// ICascadeSettings: 'CascadeSettings' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union Cascade2Union(IPresampledProbesCascadeConfiguration, ICascadeSettings);

		/// <summary>
		/// The type of PresampledProbesRuntimeConfiguration.Cascade1, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPresampledProbesCascadeConfiguration: 'PresampledProbesCascadeConfiguration' from Dingo, Dingo_1.0.32.5.<br/>
		/// ICascadeSettings: 'CascadeSettings' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union Cascade1Union(IPresampledProbesCascadeConfiguration, ICascadeSettings);

		/// <remarks>
		/// Cascade3: 'PresampledProbesCascadeConfiguration' in Dingo, Dingo_1.0.32.5, 'CascadeSettings' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { VolumeResolution: 10, GiGridLevelTarget: 0, VoxelWorldSize: -1.0 } in Dingo, { GiGridLevelTarget: 0, VolumeResolution: 10, VoxelWorldSize: -1.0 } in Dingo_1.0.32.5, { VoxelWorldSize: -1.0, VolumeResolution: 10, GiGridLevelTarget: 0 } in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		Cascade3Union Cascade3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cascade2: 'PresampledProbesCascadeConfiguration' in Dingo, Dingo_1.0.32.5, 'CascadeSettings' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { VolumeResolution: 25, GiGridLevelTarget: 1, VoxelWorldSize: -1.0 } in Dingo, { GiGridLevelTarget: 1, VolumeResolution: 25, VoxelWorldSize: -1.0 } in Dingo_1.0.32.5, { VoxelWorldSize: -1.0, VolumeResolution: 25, GiGridLevelTarget: 1 } in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		Cascade2Union Cascade2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cascade1: 'PresampledProbesCascadeConfiguration' in Dingo, Dingo_1.0.32.5, 'CascadeSettings' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { VolumeResolution: 50, GiGridLevelTarget: 2, VoxelWorldSize: -1.0 } in Dingo, { GiGridLevelTarget: 2, VolumeResolution: 50, VoxelWorldSize: -1.0 } in Dingo_1.0.32.5, { VoxelWorldSize: -1.0, VolumeResolution: 50, GiGridLevelTarget: 2 } in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		Cascade1Union Cascade1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDirectionOffsetAmount: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: -1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float ViewDirectionOffsetAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CascadeCount: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		uint CascadeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawPresampledSkyvis: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool DebugDrawPresampledSkyvis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugLockView: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool DebugLockView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDirectionOffsetEnabled: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool ViewDirectionOffsetEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawCascades: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool DebugDrawCascades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugDrawStatistics: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool DebugDrawStatistics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
