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
	/// SubnetSettingCollection, declared in FC26, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26, Roboto.<br/>
	/// </remarks>
	public interface ISubnetSettingCollection :
		IDataContainer
	{
		/// <remarks>
		/// SubnetSettingList: 'SubnetSettings[]' in FC26.<br/>
		/// Flags: Homogeneous in FC26.<br/>
		/// </remarks>
		IList<ISubnetSettings> SubnetSettingList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubnetSettingCollectionDummyForRetailCompilation: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool SubnetSettingCollectionDummyForRetailCompilation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
