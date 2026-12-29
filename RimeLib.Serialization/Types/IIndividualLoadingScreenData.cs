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
	/// IndividualLoadingScreenData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IIndividualLoadingScreenData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ScreenData: 'LoadScreenData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILoadScreenData?> ScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLevelID: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string DefaultLevelID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstBootData: 'LoadScreenData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILoadScreenData? FirstBootData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HostMigrationData: 'LoadScreenData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILoadScreenData? HostMigrationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuildingShaderString: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference BuildingShaderString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
