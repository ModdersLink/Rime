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
	/// StrandHairCollider, declared in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Kingston, Talladega, ValueType in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IStrandHairCollider
	{
		/// <remarks>
		/// ParentJointIndex: 'UInt32' in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Talladega.<br/>
		/// Default: 0 in Excalibur, Kingston.<br/>
		/// </remarks>
		uint ParentJointIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinningJointWeightsSecondEnd: 'Float32[]' in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<float> SkinningJointWeightsSecondEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinningJointIds: 'UInt32[]' in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<uint> SkinningJointIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinningJointWeights: 'Float32[]' in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<float> SkinningJointWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinningJointIdsSecondEnd: 'UInt32[]' in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<uint> SkinningJointIdsSecondEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsExternal: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsExternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerModel: 'ModelHandle' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IModelHandle OwnerModel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
