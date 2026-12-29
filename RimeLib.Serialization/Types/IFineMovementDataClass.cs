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
	/// FineMovementDataClass, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IFineMovementDataClass :
		IDataContainer
	{
		/// <remarks>
		/// FineMovementBinding: 'PamCreatureFineMovementBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { AntInFine: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RelativeFrontBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FineMoveTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamCreatureFineMovementBinding FineMovementBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FineMovementContextDatabase: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef FineMovementContextDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
