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
	/// SimableHairGroupMetaData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ISimableHairGroupMetaData :
		IHairGroupMetaData
	{
		/// <remarks>
		/// SkinEndPoints: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		new bool SkinEndPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimParams: 'StrandSimParams' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Gravity: { x: 0.0, y: -9.81, z: 0.0 }, LocalShapeFactor: { _field_0xc2c30bca: 0.5, _field_0xf01a06e9: 1.0, _field_0xdd11c3b8: 0.5, _field_0x06f02a71: 0.5, _field_0x567f7a40: 0.5, _field_0x824df8d5: 1.0, RadiusParameterEnd: 1.0 }, AnchorConstraints: { _field_0xea4e9101: 1.0, _field_0x2e18a25b: 1.0, _field_0xf01a06e9: 0.0, RadiusParameterEnd: 1.0 }, PointRadiusScale: { _field_0xf7f245dc: 1.0, _field_0x6952387e: 1.0, _field_0xf01a06e9: 0.0, RadiusParameterEnd: 1.0 }, _field_0x7d0d53ce: 1.0, _field_0x60135532: 1.0, _field_0x026b780c: 0.0, Damping: 0.0, ColliderFrictionFactor: 0.5, _field_0x07217b7c: 5, _field_0x69f19622: 0.0, _field_0x74d42d84: 0.0, _field_0x572ec752: 1.0, _field_0xe995dd44: 0.1, _field_0x71625367: 0, _field_0x2c16ad5c: 0.0, SpecifyIterationCount: false } in Dingo, { Gravity: { X: 0.0, Y: -9.81, Z: 0.0 }, LocalShapeFactor: { TwistFactorBegin: 0.5, TwistFactorEnd: 0.5, RodStiffness: 1.0, ShapeFactorBegin: 0.5, ParameterBegin: 1.0, ShapeFactorEnd: 0.5, ParameterEnd: 1.0 }, AnchorConstraints: { AnchorDistanceEnd: 1.0, ParameterBegin: 0.0, AnchorDistanceBegin: 1.0, ParameterEnd: 1.0 }, PointRadiusScale: { ScaleEnd: 1.0, ParameterBegin: 0.0, ScaleBegin: 1.0, ParameterEnd: 1.0 }, InternalFrictionFactor: 0.1, _field_0x0e162f5a: 0.0, Damping: 0.0, ColliderFrictionFactor: 0.5, VolumePreservationFactor: 0.0, WindFactor: 0.0, DefaultIterationCount: 0, HairMassMultiplier: 1.0, LongRangeStrandLengthConstraintFactor: 0.0, IterationCount: 5, LiftForceCoefficient: 1.0, ShapeDragForceCoefficient: 1.0, SpecifyIterationCount: false } in Dingo_1.0.32.5, { Gravity: { x: 0.0, y: -9.81, z: 0.0 }, LocalShapeFactor: { StrandParameterEnd: 1.0, BeginConstraintFactor: 0.5, StrandParameter: 1.0, TwistFactorEnd: 0.5, EndConstraintFactor: 0.5, TwistFactorBegin: 0.5, RodStiffness: 1.0 }, PointRadiusScale: { PointRadiusScaleParameterEnd: 1.0, PointRadiusScaleBegin: 1.0, PointRadiusScaleEnd: 1.0, PointRadiusScaleParameterBegin: 0.0 }, ShapeDragForceCoefficient: 1.0, IterationCount: 5, VolumePreservationFactor: 0.0, WindFactor: 0.0, DefaultIterationCount: 0, LongRangeStrandLengthConstraintFactor: 0.0, ColliderFrictionFactor: 0.5, LiftForceCoefficient: 1.0, Damping: 0.0, InternalFrictionFactor: 0.1, HairMassMultiplier: 1.0, SpecifyIterationCount: false } in FC25, Madden25, Madden26, { Gravity: { x: 0.0, y: -9.81, z: 0.0 }, LocalShapeFactor: { StrandParameterEnd: 1.0, BeginConstraintFactor: 0.5, StrandParameter: 1.0, TwistFactorEnd: 0.5, EndConstraintFactor: 0.5, TwistFactorBegin: 0.5, RodStiffness: 1.0 }, PointRadiusScale: { PointRadiusScaleParameterEnd: 1.0, PointRadiusScaleBegin: 1.0, PointRadiusScaleEnd: 1.0, PointRadiusScaleParameterBegin: 0.0 }, AnchorConstraints: { AnchorDistanceParameterEnd: 1.0, AnchorDistanceBegin: 1.0, AnchorDistanceEnd: 1.0, AnchorDistanceParameterBegin: 0.0 }, WindFactor: 0.0, ShapeDragForceCoefficient: 1.0, VolumePreservationFactor: 0.0, IterationCount: 5, InternalFrictionFactor: 0.1, DefaultIterationCount: 0, Damping: 0.0, LiftForceCoefficient: 1.0, LongRangeStrandLengthConstraintFactor: 0.0, ColliderFrictionFactor: 0.5, HairMassMultiplier: 1.0, SpecifyIterationCount: false } in FC26, { Gravity: { X: 0.0, Y: -9.81, Z: 0.0 }, LocalShapeFactor: { BeginConstraintFactor: 0.5, StrandParameterEnd: 1.0, TwistFactorBegin: 0.5, StrandParameter: 1.0, RodStiffness: 1.0, EndConstraintFactor: 0.5, TwistFactorEnd: 0.5 }, PointRadiusScale: { PointRadiusScaleParameterBegin: 0.0, PointRadiusScaleParameterEnd: 1.0, PointRadiusScaleBegin: 1.0, PointRadiusScaleEnd: 1.0 }, AnchorConstraints: { AnchorDistanceParameterBegin: 0.0, AnchorDistanceParameterEnd: 1.0, AnchorDistanceBegin: 1.0, AnchorDistanceEnd: 1.0 }, ShapeDragForceCoefficient: 1.0, LongRangeStrandLengthConstraintFactor: 0.0, WindFactor: 0.0, ColliderFrictionFactor: 0.5, DefaultIterationCount: 0, IterationCount: 5, HairMassMultiplier: 1.0, InternalFrictionFactor: 0.1, LiftForceCoefficient: 1.0, Damping: 0.0, VolumePreservationFactor: 0.0, SpecifyIterationCount: false } in Glacier, { Gravity: { x: 0.0, y: -9.81, z: 0.0 }, LocalShapeFactor: { StrandParameter: 1.0, TwistFactorEnd: 0.5, StrandParameterEnd: 1.0, TwistFactorBegin: 0.5, EndConstraintFactor: 0.5, RodStiffness: 1.0, BeginConstraintFactor: 0.5 }, PointRadiusScale: { PointRadiusScaleEnd: 1.0, PointRadiusScaleParameterEnd: 1.0, PointRadiusScaleParameterBegin: 0.0, PointRadiusScaleBegin: 1.0 }, HairMassMultiplier: 1.0, InternalFrictionFactor: 0.1, LiftForceCoefficient: 1.0, DefaultIterationCount: 0, Damping: 0.0, VolumePreservationFactor: 0.0, IterationCount: 5, LongRangeStrandLengthConstraintFactor: 0.0, WindFactor: 0.0, ColliderFrictionFactor: 0.5, ShapeDragForceCoefficient: 1.0, SpecifyIterationCount: false } in Morrison.<br/>
		/// </remarks>
		new IStrandSimParams SimParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x656738b0: '_type_0xfdc630a9' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Gravity: { x: 0.0, y: -9.81, z: 0.0 }, LocalShapeFactor: { _field_0xc2c30bca: 0.5, _field_0xf01a06e9: 1.0, _field_0xdd11c3b8: 0.5, _field_0x06f02a71: 0.5, _field_0x567f7a40: 0.5, _field_0x824df8d5: 1.0, RadiusParameterEnd: 1.0 }, AnchorConstraints: { _field_0xea4e9101: 1.0, _field_0x2e18a25b: 1.0, _field_0xf01a06e9: 0.0, RadiusParameterEnd: 1.0 }, PointRadiusScale: { _field_0xf7f245dc: 1.0, _field_0x6952387e: 1.0, _field_0xf01a06e9: 0.0, RadiusParameterEnd: 1.0 }, _field_0x026b780c: 0.0, _field_0x74d42d84: 0.0, _field_0x2c16ad5c: 0.0, ColliderFrictionFactor: 0.5, _field_0x7d0d53ce: 1.0, _field_0x69f19622: 0.0, Damping: 0.0, _field_0x60135532: 1.0, _field_0xe995dd44: 0.1, _field_0x572ec752: 1.0, _field_0xc68e1f31: false } in Dingo.<br/>
		/// </remarks>
		I_type_0xfdc630a9 _field_0x656738b0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8263a707: '_type_0x2c897e90' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: { Gravity: { X: 0.0, Y: -9.81, Z: 0.0 }, LocalShapeFactor: { TwistFactorBegin: 0.5, TwistFactorEnd: 0.5, RodStiffness: 1.0, ShapeFactorBegin: 0.5, ParameterBegin: 1.0, ShapeFactorEnd: 0.5, ParameterEnd: 1.0 }, PointRadiusScale: { ScaleEnd: 1.0, ParameterBegin: 0.0, ScaleBegin: 1.0, ParameterEnd: 1.0 }, AnchorConstraints: { AnchorDistanceEnd: 1.0, ParameterBegin: 0.0, AnchorDistanceBegin: 1.0, ParameterEnd: 1.0 }, WindFactor: 0.0, _field_0x0e162f5a: 0.0, ColliderFrictionFactor: 0.5, InternalFrictionFactor: 0.1, ShapeDragForceCoefficient: 1.0, VolumePreservationFactor: 0.0, HairMassMultiplier: 1.0, Damping: 0.0, LongRangeStrandLengthConstraintFactor: 0.0, LiftForceCoefficient: 1.0, _field_0xaca60ce5: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0x2c897e90 _field_0x8263a707
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
