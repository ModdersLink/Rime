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
	/// RegisterEIBundleCollectionEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRegisterEIBundleCollectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// BundleCollections: 'EIBundleCollectionAsset[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IEIBundleCollectionAsset?> BundleCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestingBundleCollections: 'EIBundleCollectionAsset[]' in Excalibur.<br/>
		/// Flags: Homogeneous in Excalibur.<br/>
		/// </remarks>
		IList<IEIBundleCollectionAsset?> TestingBundleCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
