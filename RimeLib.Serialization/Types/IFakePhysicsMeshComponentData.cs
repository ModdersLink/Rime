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
	/// FakePhysicsMeshComponentData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IFakePhysicsMeshComponentData :
		IMeshComponentData,
		IDiceMeshComponentData
	{
		/// <remarks>
		/// BoneFakePhysics: 'BoneFakePhysicsData[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		new IList<IBoneFakePhysicsData?> BoneFakePhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Skeleton: 'SkeletonAsset' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Incom, Kingston, Madden25, Madden26, Morrison, Talladega, Walrus.<br/>
		/// </remarks>
		new ISkeletonAsset? Skeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoosePartPhysics: 'NetworkableLoosePartPhysicsData[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<INetworkableLoosePartPhysicsData?> LoosePartPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshTransforms: 'LinearTransform[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		new IList<ILinearTransform> MeshTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtractMeshTransforms: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: false in Incom, Walrus.<br/>
		/// </remarks>
		new bool ExtractMeshTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
