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
	/// EvaluationEngineAssetsInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IEvaluationEngineAssetsInterface :
		IAntAsset
	{
		/// <remarks>
		/// XG_SDNN_List: 'SDNNAssetList' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISDNNAssetList? XG_SDNN_List
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XP_SDNN_List: 'SDNNAssetList' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISDNNAssetList? XP_SDNN_List
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XGOnnxModelList: 'GDAModelListAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IGDAModelListAsset? XGOnnxModelList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
