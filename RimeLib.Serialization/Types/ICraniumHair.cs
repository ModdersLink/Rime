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
	/// CraniumHair, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumHair :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// HairName: 'CString' in FC25, FC26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string HairName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairData: 'CraniumHairData[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<ICraniumHairData?> HairData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TertiaryColor: 'Vec3' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC26.<br/>
		/// </remarks>
		IVec3 TertiaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryColor: 'Vec3' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC26.<br/>
		/// </remarks>
		IVec3 SecondaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryColor: 'Vec3' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC26.<br/>
		/// </remarks>
		IVec3 PrimaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairTypes: 'CraniumHairType[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<CraniumHairType> HairTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairID: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int HairID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
