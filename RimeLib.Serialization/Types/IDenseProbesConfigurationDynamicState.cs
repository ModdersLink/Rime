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
	/// DenseProbesConfigurationDynamicState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IDenseProbesConfigurationDynamicState
	{
		/// <remarks>
		/// MaxProbeVolumeCount: 'QualityScalableInt' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Low: 0, Medium: 0, High: -1, Ultra: -1 } in Beyond, { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, { Low: 0, Medium: 0, High: 0, Ultra: 0 } in FC26.<br/>
		/// </remarks>
		IQualityScalableInt MaxProbeVolumeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxProbeUploadCount: 'QualityScalableInt' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, { Low: 0, Medium: 0, High: 0, Ultra: 0 } in FC26.<br/>
		/// </remarks>
		IQualityScalableInt MaxProbeUploadCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeResolutionY: 'QualityScalableInt' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, { Low: 0, Medium: 0, High: 0, Ultra: 0 } in FC26.<br/>
		/// </remarks>
		IQualityScalableInt ProbeResolutionY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeResolutionX: 'QualityScalableInt' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, { Low: 0, Medium: 0, High: 0, Ultra: 0 } in FC26.<br/>
		/// </remarks>
		IQualityScalableInt ProbeResolutionX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeResolutionZ: 'QualityScalableInt' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, { Low: 0, Medium: 0, High: 0, Ultra: 0 } in FC26.<br/>
		/// </remarks>
		IQualityScalableInt ProbeResolutionZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, false in FC26.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceOffsetAlongNormalEnabled: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, false in FC26.<br/>
		/// </remarks>
		bool DistanceOffsetAlongNormalEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxProbeVolumePromotionsPerFrame: 'QualityScalableInt' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { Low: -1, Medium: -1, High: -1, Ultra: -1 } in Dingo, Dingo_1.0.32.5, Glacier, Madden26, { Low: 0, Medium: 0, High: 0, Ultra: 0 } in FC26.<br/>
		/// </remarks>
		IQualityScalableInt MaxProbeVolumePromotionsPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
