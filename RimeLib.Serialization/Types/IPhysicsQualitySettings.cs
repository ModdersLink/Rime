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
	/// PhysicsQualitySettings, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPhysicsQualitySettings :
		ISystemSettings
	{
		/// <remarks>
		/// High: 'FBPhysicsBodyQualityData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { CollisionTanFeatureAngleMin: 0.07, SolverIterationCount: 20, DynamicPartitionCount: 6, CollisionCloseApproachDistanceMin: 0.01, CollisionTanFeatureAngleMax: 0.4, CorrectedPartitionCount: 1, CollisionCloseApproachDistanceMax: 0.1, ConstrainedByQualities: { High: true, Medium: false, Low: false }, CollidesWithQualities: { High: true, Medium: false, Low: false }, SimplifiedHeightfieldCollision: false, AutoWaking: true, UseHighFidelityMeshCollision: false } in Dingo, { CollisionCloseApproachDistanceMin: 0.01, DynamicPartitionCount: 6, CollisionTanFeatureAngleMin: 0.07, CollisionCloseApproachDistanceMax: 0.1, SolverIterationCount: 20, CorrectedPartitionCount: 1, CollisionTanFeatureAngleMax: 0.4, ConstrainedByQualities: { Medium: false, High: true, Low: false }, CollidesWithQualities: { Medium: false, High: true, Low: false }, UseHighFidelityMeshCollision: false, SimplifiedHeightfieldCollision: false, AutoWaking: true } in Dingo_1.0.32.5, { DynamicPartitionCount: 1, CorrectedPartitionCount: 1, SolverIterationCount: 20, CollidesWithQualities: { Low: false, High: true, Medium: false }, SimplifiedHeightfieldCollision: false } in FC25, Madden25, { DynamicPartitionCount: 6, CollisionTanFeatureAngleMax: 0.4, CorrectedPartitionCount: 1, CollisionTanFeatureAngleMin: 0.07, CollisionCloseApproachDistanceMax: 0.1, SolverIterationCount: 20, CollisionCloseApproachDistanceMin: 0.01, ConstrainedByQualities: { Low: false, High: true, Medium: false }, CollidesWithQualities: { Low: false, High: true, Medium: false }, AutoWaking: true, SimplifiedHeightfieldCollision: false, UseHighFidelityMeshCollision: false } in FC26, { CollisionTanFeatureAngleMin: 0.07, CollisionTanFeatureAngleMax: 0.4, DynamicPartitionCount: 6, CorrectedPartitionCount: 1, CollisionCloseApproachDistanceMin: 0.01, SolverIterationCount: 20, CollisionCloseApproachDistanceMax: 0.1, CollidesWithQualities: { Low: false, High: true, Medium: false }, ConstrainedByQualities: { Low: false, High: true, Medium: false }, UseHighFidelityMeshCollision: false, AutoWaking: true, SimplifiedHeightfieldCollision: false } in Glacier.<br/>
		/// </remarks>
		IFBPhysicsBodyQualityData High
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Medium: 'FBPhysicsBodyQualityData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { CollisionTanFeatureAngleMin: 0.07, SolverIterationCount: 5, DynamicPartitionCount: 1, CollisionCloseApproachDistanceMin: 0.01, CollisionTanFeatureAngleMax: 0.27, CorrectedPartitionCount: 0, CollisionCloseApproachDistanceMax: 0.06, ConstrainedByQualities: { High: true, Medium: true, Low: false }, CollidesWithQualities: { High: true, Medium: true, Low: false }, SimplifiedHeightfieldCollision: true, AutoWaking: false, UseHighFidelityMeshCollision: false } in Dingo, { CollisionCloseApproachDistanceMin: 0.01, DynamicPartitionCount: 1, CollisionTanFeatureAngleMin: 0.07, CollisionCloseApproachDistanceMax: 0.06, SolverIterationCount: 5, CorrectedPartitionCount: 0, CollisionTanFeatureAngleMax: 0.27, ConstrainedByQualities: { Medium: true, High: true, Low: false }, CollidesWithQualities: { Medium: true, High: true, Low: false }, UseHighFidelityMeshCollision: false, SimplifiedHeightfieldCollision: true, AutoWaking: false } in Dingo_1.0.32.5, { DynamicPartitionCount: 1, CorrectedPartitionCount: 0, SolverIterationCount: 5, CollidesWithQualities: { Low: false, High: true, Medium: true }, SimplifiedHeightfieldCollision: true } in FC25, Madden25, { DynamicPartitionCount: 1, CollisionTanFeatureAngleMax: 0.27, CorrectedPartitionCount: 0, CollisionTanFeatureAngleMin: 0.07, CollisionCloseApproachDistanceMax: 0.06, SolverIterationCount: 5, CollisionCloseApproachDistanceMin: 0.01, ConstrainedByQualities: { Low: false, High: true, Medium: true }, CollidesWithQualities: { Low: false, High: true, Medium: true }, AutoWaking: false, SimplifiedHeightfieldCollision: true, UseHighFidelityMeshCollision: false } in FC26, { CollisionTanFeatureAngleMin: 0.07, CollisionTanFeatureAngleMax: 0.27, DynamicPartitionCount: 1, CorrectedPartitionCount: 0, CollisionCloseApproachDistanceMin: 0.01, SolverIterationCount: 5, CollisionCloseApproachDistanceMax: 0.06, CollidesWithQualities: { Low: false, High: true, Medium: true }, ConstrainedByQualities: { Low: false, High: true, Medium: true }, UseHighFidelityMeshCollision: false, AutoWaking: false, SimplifiedHeightfieldCollision: true } in Glacier.<br/>
		/// </remarks>
		IFBPhysicsBodyQualityData Medium
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Low: 'FBPhysicsBodyQualityData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { CollisionTanFeatureAngleMin: 0.07, SolverIterationCount: 5, DynamicPartitionCount: 1, CollisionCloseApproachDistanceMin: 0.01, CollisionTanFeatureAngleMax: 0.27, CorrectedPartitionCount: 0, CollisionCloseApproachDistanceMax: 0.06, ConstrainedByQualities: { High: true, Medium: true, Low: true }, CollidesWithQualities: { High: true, Medium: false, Low: false }, SimplifiedHeightfieldCollision: true, AutoWaking: false, UseHighFidelityMeshCollision: false } in Dingo, { CollisionCloseApproachDistanceMin: 0.01, DynamicPartitionCount: 1, CollisionTanFeatureAngleMin: 0.07, CollisionCloseApproachDistanceMax: 0.06, SolverIterationCount: 5, CorrectedPartitionCount: 0, CollisionTanFeatureAngleMax: 0.27, ConstrainedByQualities: { Medium: true, High: true, Low: true }, CollidesWithQualities: { Medium: false, High: true, Low: false }, UseHighFidelityMeshCollision: false, SimplifiedHeightfieldCollision: true, AutoWaking: false } in Dingo_1.0.32.5, { DynamicPartitionCount: 1, CorrectedPartitionCount: 0, SolverIterationCount: 5, CollidesWithQualities: { Low: false, High: true, Medium: false }, SimplifiedHeightfieldCollision: true } in FC25, Madden25, { DynamicPartitionCount: 1, CollisionTanFeatureAngleMax: 0.27, CorrectedPartitionCount: 0, CollisionTanFeatureAngleMin: 0.07, CollisionCloseApproachDistanceMax: 0.06, SolverIterationCount: 5, CollisionCloseApproachDistanceMin: 0.01, ConstrainedByQualities: { Low: true, High: true, Medium: true }, CollidesWithQualities: { Low: false, High: true, Medium: false }, AutoWaking: false, SimplifiedHeightfieldCollision: true, UseHighFidelityMeshCollision: false } in FC26, { CollisionTanFeatureAngleMin: 0.07, CollisionTanFeatureAngleMax: 0.27, DynamicPartitionCount: 1, CorrectedPartitionCount: 0, CollisionCloseApproachDistanceMin: 0.01, SolverIterationCount: 5, CollisionCloseApproachDistanceMax: 0.06, CollidesWithQualities: { Low: false, High: true, Medium: false }, ConstrainedByQualities: { Low: true, High: true, Medium: true }, UseHighFidelityMeshCollision: false, AutoWaking: false, SimplifiedHeightfieldCollision: true } in Glacier.<br/>
		/// </remarks>
		IFBPhysicsBodyQualityData Low
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
