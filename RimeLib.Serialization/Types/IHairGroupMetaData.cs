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
	/// HairGroupMetaData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IHairGroupMetaData :
		IHairDisplayGroup
	{
		/// <remarks>
		/// SkinEndPoints: 'Boolean' in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// </remarks>
		bool SkinEndPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimParams: 'StrandSimParams' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Talladega.<br/>
		/// Default: { Gravity: { x: 0.0, y: -9.81, z: 0.0 }, LocalShapeFactor: { StrandParameterEnd: 1.0, BeginConstraintFactor: 0.5, StrandParameter: 1.0, TwistFactorEnd: 0.5, EndConstraintFactor: 0.5, TwistFactorBegin: 0.5, RodStiffness: 1.0 }, ShapeDragForceCoefficient: 1.0, VolumePreservationFactor: 0.0, StrandScaling: 1.0, WindFactor: 0.0, IterationCount: 5, LongRangeStrandLengthConstraintFactor: 0.0, ColliderFrictionFactor: 0.5, TessellationPointCount: 8, LiftForceCoefficient: 1.0, Damping: 0.0, InternalFrictionFactor: 0.1, HairMassMultiplier: 1.0, SpecifyIterationCount: false } in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		IStrandSimParams SimParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TessellationPointCount: 'StrandTessellationType' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 8 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		StrandTessellationType TessellationPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTessellation: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		uint RenderTessellation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x837ef657: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x837ef657
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disable: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool Disable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x13cdf647: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x13cdf647
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf9fecb8f: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xf9fecb8f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusMode: 'Boolean' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		bool FocusMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb2ad7658: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0xb2ad7658
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideSimParams: 'StrandSimParams' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { Gravity: { X: 0.0, Y: -9.81, Z: 0.0 }, LocalShapeFactor: { StrandParameterEnd: 1.0, StrandParameter: 1.0, TwistFactorBegin: 0.5, BeginConstraintFactor: 0.5, EndConstraintFactor: 0.5, TwistFactorEnd: 0.5 }, ShapeDragForceCoefficient: 1.0, VolumePreservationFactor: 0.0, StrandScaling: 1.0, WindFactor: 0.0, IterationCount: 5, LongRangeStrandLengthConstraintFactor: 0.0, ColliderFrictionFactor: 0.5, TessellationPointCount: 8, LiftForceCoefficient: 1.0, Damping: 0.0, InternalFrictionFactor: 0.1, HairMassMultiplier: 1.0, SpecifyIterationCount: false } in Kingston.<br/>
		/// </remarks>
		IStrandSimParams OverrideSimParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
