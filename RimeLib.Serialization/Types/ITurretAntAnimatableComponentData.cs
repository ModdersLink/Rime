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
	/// TurretAntAnimatableComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface ITurretAntAnimatableComponentData :
		ILodAntAnimatableComponentData
	{
		/// <remarks>
		/// TurretBinding: 'TurretAntLodBinding' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// Default: { TargetingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitReactionsEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DecorEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsRegrowing: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1.<br/>
		/// </remarks>
		ITurretAntLodBinding TurretBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
