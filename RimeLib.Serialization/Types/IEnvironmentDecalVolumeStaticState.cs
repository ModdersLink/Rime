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
	/// EnvironmentDecalVolumeStaticState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable | ValueType in FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IEnvironmentDecalVolumeStaticState
	{
		/// <remarks>
		/// Template: 'EnvironmentDecalVolumeTemplateBaseData' in Beyond, Excalibur, Kingston, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		IEnvironmentDecalVolumeTemplateBaseData? Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingDistance: 'QualityScalableFloat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0 } in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, { Low: 85.0, Medium: 200.0, High: 250.0, Ultra: 250.0 } in Dingo, Dingo_1.0.32.5, { Low: 0.0, Medium: 0.0, High: 0.0, Ultra: 0.0, Cinematic: 0.0 } in Walrus.<br/>
		/// </remarks>
		IQualityScalableFloat CullingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSortingPriority: 'UInt8' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 255 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		byte OverrideSortingPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformSpace: 'TransformSpaceHandle' in Beyond, Dingo, Dingo_1.0.32.5, Incom.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Incom.<br/>
		/// </remarks>
		ITransformSpaceHandle TransformSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateData: 'EnvironmentDecalVolumeTemplateBaseData' in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IEnvironmentDecalVolumeTemplateBaseData? TemplateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTransparent: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsTransparent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDetachedFromSimulation: 'Boolean' in Incom, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3.<br/>
		/// Default: false in Incom, PVZGW3.<br/>
		/// </remarks>
		bool IsDetachedFromSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentModel: 'ModelHandle' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		IModelHandle ParentModel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
