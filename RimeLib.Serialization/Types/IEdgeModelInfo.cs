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
	/// EdgeModelInfo, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IEdgeModelInfo
	{
		/// <remarks>
		/// EdgeModelsData: 'EdgeModelsBaseData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IEdgeModelsBaseData? EdgeModelsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsData: 'ComponentEntityData[]' in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IComponentEntityData?> PhysicsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeModelToPhysicsAsset: 'UInt32[]' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<uint> EdgeModelToPhysicsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EdgeModelToScaleFactor: 'Float32[]' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<float> EdgeModelToScaleFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniquePhysicsAssets: 'PhysicsAsset[]' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<IPhysicsAsset?> UniquePhysicsAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x054b9d66: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x054b9d66
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0c811cb9: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0x0c811cb9
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigidBodies: 'RigidBodyData[]' in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IList<IRigidBodyData?> RigidBodies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
