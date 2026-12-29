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
	/// RiggingTransformSpaceComponentData, declared in Beyond, Excalibur, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRiggingTransformSpaceComponentData :
		ITransformSpaceComponentData
	{
		/// <remarks>
		/// OffsetJointGameStates: 'AntRef' in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Talladega, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Roboto.<br/>
		/// </remarks>
		IAntRef OffsetJointGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SceneOpMatrixAsset: 'AntRef' in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Talladega, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Talladega, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Roboto.<br/>
		/// </remarks>
		IAntRef SceneOpMatrixAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofSetLists_ToReset: 'AntRef[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IAntRef> DofSetLists_ToReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofSets_ToReset: 'AntRef[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IAntRef> DofSets_ToReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetFaceRigamateExprState: 'AntRef' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Talladega.<br/>
		/// </remarks>
		IAntRef ResetFaceRigamateExprState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
