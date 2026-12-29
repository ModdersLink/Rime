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
	/// PhysicsBalanceSceneOpAsset, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IPhysicsBalanceSceneOpAsset :
		ISceneOpAsset
	{
		/// <summary>
		/// The type of PhysicsBalanceSceneOpAsset.SupportRadius, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// float: 'Float32' from FC25, Morrison.<br/>
		/// </remarks>
		public union SupportRadiusUnion(IAntAsset?, float);

		/// <summary>
		/// The type of PhysicsBalanceSceneOpAsset.BalanceOutput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// IFloatAsset?: 'FloatAsset' from FC25, Morrison.<br/>
		/// </remarks>
		public union BalanceOutputUnion(IAntAsset?, IFloatAsset?);

		/// <remarks>
		/// _field_0x1579fc35: 'AntAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAntAsset? _field_0x1579fc35
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaba47a57: 'AntAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAntAsset? _field_0xaba47a57
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8de125bc: 'AntAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAntAsset? _field_0x8de125bc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportJoints: 'JointMapTemplateIDAsset[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IJointMapTemplateIDAsset?> SupportJoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportPoints: 'AntAsset[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAntAsset?> SupportPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x771351ba: 'AntAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAntAsset? _field_0x771351ba
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x336bf80a: 'AntAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAntAsset? _field_0x336bf80a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8ea0a202: 'AntAsset' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IAntAsset? _field_0x8ea0a202
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportRadius: 'AntAsset' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, 'Float32' in FC25, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1.0 in FC25, Morrison.<br/>
		/// </remarks>
		SupportRadiusUnion SupportRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseContacts: 'AntAsset' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? UseContacts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BalanceOutput: 'AntAsset' in Dingo_1.0.32.5, FC26, Glacier, Madden25, Madden26, 'FloatAsset' in FC25, Morrison.<br/>
		/// Flags: none in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		BalanceOutputUnion BalanceOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoveryPoint: 'Vector3Asset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IVector3Asset? RecoveryPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PipelineConfiguration: 'PhysicsPipelineDataAsset' in FC25, Morrison.<br/>
		/// Flags: none in FC25, Morrison.<br/>
		/// </remarks>
		IPhysicsPipelineDataAsset? PipelineConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportAreaScale: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1.0 in FC25, Morrison.<br/>
		/// </remarks>
		float SupportAreaScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportPolygonScale: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1.0 in FC25, Morrison.<br/>
		/// </remarks>
		float SupportPolygonScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightScale: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1.0 in FC25, Morrison.<br/>
		/// </remarks>
		float WeightScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportDistanceScale: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1.0 in FC25, Morrison.<br/>
		/// </remarks>
		float SupportDistanceScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
