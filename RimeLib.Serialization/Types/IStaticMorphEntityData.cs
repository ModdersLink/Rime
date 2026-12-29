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
	/// StaticMorphEntityData, declared in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IStaticMorphEntityData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of StaticMorphEntityData.ModelPose, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISparseTransformArray: 'SparseTransformArray' from Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// IList&lt;ILinearTransform&gt;: 'LinearTransform[]' from Contact.<br/>
		/// </remarks>
		public union ModelPoseUnion(ISparseTransformArray, IList<ILinearTransform>);

		/// <remarks>
		/// ModelPose: 'SparseTransformArray' in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'LinearTransform[]' in Contact.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Default: { Indices: null, Transforms: null, Count: 0 } in Beyond, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, PVZGW3, Talladega, Walrus, { Transforms: null, Indices: null, Count: 0 } in Morrison, Roboto.<br/>
		/// </remarks>
		ModelPoseUnion ModelPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Targets: 'MorphTargets' in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: none in Beyond, Contact, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		IMorphTargets? Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BasePose: 'SparseTransformArray' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Indices: null, Transforms: null, Count: 0 } in Contact.<br/>
		/// </remarks>
		ISparseTransformArray BasePose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InverseModelPose: 'LinearTransform[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILinearTransform> InverseModelPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneNames: 'CString[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<string> BoneNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkeletalHierarchy: 'Int32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<int> SkeletalHierarchy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableAdditiveBoneOffsets: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool DisableAdditiveBoneOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
