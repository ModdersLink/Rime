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
	/// ProceduralAwareness2TargetQueryComponentData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IProceduralAwareness2TargetQueryComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Binding: 'ProceduralAwareness2TargetQueryComponentBinding' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { FoundTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana.<br/>
		/// </remarks>
		IProceduralAwareness2TargetQueryComponentBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterHash: 'UInt32[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<uint> FilterHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
